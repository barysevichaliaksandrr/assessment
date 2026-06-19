namespace Assessment.DataProcessor.Models;

public sealed class MeterReadingEntity
{
    public Guid Id { get; init; }

    public required string Type { get; init; }

    public required string Name { get; init; }

    public required string Payload { get; init; }

    public DateTimeOffset IngestedAt { get; init; }

    public required string Source { get; init; }

    public DateTimeOffset ProcessedAt { get; init; }
}
