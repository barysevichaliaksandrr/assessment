using Assessment.DataProcessor.Models;

namespace Assessment.DataProcessor.Services;

public interface IMeterReadingProcessorService
{
    Task ProcessAsync(MeterReadingMessage message, CancellationToken cancellationToken = default);
}
