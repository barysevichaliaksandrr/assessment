namespace Assessment.DataProcessor.Services;

public sealed class RabbitMqConsumerBackgroundService(
    IRabbitMqConsumer consumer,
    ILogger<RabbitMqConsumerBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("RabbitMQ consumer background service started.");

        try
        {
            await consumer.StartConsumingAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "RabbitMQ consumer stopped unexpectedly.");
            throw;
        }
    }
}
