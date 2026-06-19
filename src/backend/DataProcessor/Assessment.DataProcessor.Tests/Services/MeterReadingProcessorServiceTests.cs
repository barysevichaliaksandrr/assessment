using System.Text.Json;
using Assessment.DataProcessor.Data;
using Assessment.DataProcessor.Models;
using Assessment.DataProcessor.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Assessment.DataProcessor.Tests.Services;

public class MeterReadingProcessorServiceTests
{
    [Fact]
    public async Task ProcessAsync_PersistsMappedEntity()
    {
        using var payload = JsonDocument.Parse("""{"energy":42.5}""");
        var message = new MeterReadingMessage(
            "energy",
            "Office",
            payload.RootElement.Clone(),
            DateTimeOffset.UtcNow);

        MeterReadingEntity? savedEntity = null;

        var repository = new Mock<IMeterReadingRepository>();
        repository
            .Setup(repo => repo.SaveAsync(It.IsAny<MeterReadingEntity>(), It.IsAny<CancellationToken>()))
            .Callback<MeterReadingEntity, CancellationToken>((entity, _) => savedEntity = entity)
            .Returns(Task.CompletedTask);

        var service = new MeterReadingProcessorService(
            repository.Object,
            NullLogger<MeterReadingProcessorService>.Instance);

        await service.ProcessAsync(message);

        savedEntity.Should().NotBeNull();
        savedEntity!.Type.Should().Be("energy");
        savedEntity.Name.Should().Be("Office");
        savedEntity.Payload.Should().Be("""{"energy":42.5}""");
        savedEntity.Source.Should().Be("MetricsApi");
        savedEntity.IngestedAt.Should().Be(message.IngestedAt);
        savedEntity.ProcessedAt.Should().BeOnOrBefore(DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task ProcessAsync_PropagatesException_WhenRepositoryFails()
    {
        using var payload = JsonDocument.Parse("""{"energy":1}""");
        var message = new MeterReadingMessage(
            "energy",
            "Kitchen",
            payload.RootElement.Clone(),
            DateTimeOffset.UtcNow);

        var repository = new Mock<IMeterReadingRepository>();
        repository
            .Setup(repo => repo.SaveAsync(It.IsAny<MeterReadingEntity>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Database unavailable"));

        var service = new MeterReadingProcessorService(
            repository.Object,
            NullLogger<MeterReadingProcessorService>.Instance);

        var act = () => service.ProcessAsync(message);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
