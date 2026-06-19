using System.Text.Json;
using Assessment.DataProcessor.Data;
using Assessment.DataProcessor.Models;

namespace Assessment.DataProcessor.Services;

public sealed class MeterReadingProcessorService(
    IMeterReadingRepository repository,
    ILogger<MeterReadingProcessorService> logger) : IMeterReadingProcessorService
{
    public async Task ProcessAsync(MeterReadingMessage message, CancellationToken cancellationToken = default)
    {
        var entity = new MeterReadingEntity
        {
            Id = Guid.NewGuid(),
            Type = message.Type,
            Name = message.Name,
            Payload = message.Payload.GetRawText(),
            IngestedAt = message.IngestedAt,
            Source = message.Source,
            ProcessedAt = DateTimeOffset.UtcNow
        };

        await repository.SaveAsync(entity, cancellationToken);

        logger.LogInformation(
            "Persisted meter reading {Type}/{Name} from {Source}.",
            message.Type,
            message.Name,
            message.Source);
    }
}
