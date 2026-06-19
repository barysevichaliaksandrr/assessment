using Assessment.DataProcessor.Models;

namespace Assessment.DataProcessor.Data;

public interface IMeterReadingRepository
{
    Task SaveAsync(MeterReadingEntity entity, CancellationToken cancellationToken = default);

    Task<long> CountAsync(CancellationToken cancellationToken = default);
}
