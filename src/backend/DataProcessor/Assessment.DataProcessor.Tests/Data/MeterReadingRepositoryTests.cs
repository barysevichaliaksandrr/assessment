using Assessment.DataProcessor.Data;
using Assessment.DataProcessor.Models;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Assessment.DataProcessor.Tests.Data;

public class MeterReadingRepositoryTests
{
    [Fact]
    public async Task SaveAsync_PersistsEntity()
    {
        await using var dbContext = CreateDbContext();
        var repository = new MeterReadingRepository(dbContext);

        var entity = new MeterReadingEntity
        {
            Id = Guid.NewGuid(),
            Type = "motion",
            Name = "Corridor",
            Payload = """{"motionDetected":true}""",
            IngestedAt = DateTimeOffset.UtcNow,
            Source = "MetricsApi",
            ProcessedAt = DateTimeOffset.UtcNow
        };

        await repository.SaveAsync(entity);

        dbContext.MeterReadings.Should().ContainSingle()
            .Which.Name.Should().Be("Corridor");
    }

    [Fact]
    public async Task CountAsync_ReturnsPersistedCount()
    {
        await using var dbContext = CreateDbContext();
        var repository = new MeterReadingRepository(dbContext);

        await repository.SaveAsync(CreateEntity("Kitchen"));
        await repository.SaveAsync(CreateEntity("Office"));

        var count = await repository.CountAsync();

        count.Should().Be(2);
    }

    private static MeterReadingDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<MeterReadingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new MeterReadingDbContext(options);
    }

    private static MeterReadingEntity CreateEntity(string name) => new()
    {
        Id = Guid.NewGuid(),
        Type = "energy",
        Name = name,
        Payload = """{"energy":1}""",
        IngestedAt = DateTimeOffset.UtcNow,
        Source = "MetricsApi",
        ProcessedAt = DateTimeOffset.UtcNow
    };
}
