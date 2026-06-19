using Assessment.DataProcessor.Configuration;
using Assessment.DataProcessor.Data;
using Assessment.DataProcessor.HealthChecks;
using Assessment.DataProcessor.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console());

    builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection(RabbitMqOptions.SectionName));
    builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.SectionName));

    var databaseOptions = builder.Configuration
        .GetSection(DatabaseOptions.SectionName)
        .Get<DatabaseOptions>() ?? new DatabaseOptions();

    builder.Services.AddDbContext<MeterReadingDbContext>(options =>
        options.UseNpgsql(databaseOptions.ConnectionString));

    builder.Services.AddScoped<IMeterReadingRepository, MeterReadingRepository>();
    builder.Services.AddScoped<IMeterReadingProcessorService, MeterReadingProcessorService>();
    builder.Services.AddSingleton<IRabbitMqConsumer, RabbitMqConsumer>();
    builder.Services.AddHostedService<RabbitMqConsumerBackgroundService>();

    builder.Services.AddOpenApi();
    builder.Services.AddHealthChecks()
        .AddCheck<RabbitMqHealthCheck>("rabbitmq")
        .AddCheck<DatabaseHealthCheck>("database");

    var app = builder.Build();

    await using (var scope = app.Services.CreateAsyncScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<MeterReadingDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
    }

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseSerilogRequestLogging();
    app.UseHttpsRedirection();
    app.MapHealthChecks("/health");

    app.MapGet("/info", () => Results.Ok(new
    {
        service = "DataProcessor",
        status = "running",
        description = "Consumes meter readings from RabbitMQ and persists them to PostgreSQL."
    }));

    app.MapGet("/stats", async (IMeterReadingRepository repository, CancellationToken cancellationToken) =>
    {
        var count = await repository.CountAsync(cancellationToken);
        return Results.Ok(new { persistedReadings = count });
    });

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Data Processor terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}
