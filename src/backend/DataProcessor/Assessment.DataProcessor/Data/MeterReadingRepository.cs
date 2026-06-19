using Assessment.DataProcessor.Models;
using Microsoft.EntityFrameworkCore;

namespace Assessment.DataProcessor.Data;

public sealed class MeterReadingRepository(MeterReadingDbContext dbContext) : IMeterReadingRepository
{
    public async Task SaveAsync(MeterReadingEntity entity, CancellationToken cancellationToken = default)
    {
        dbContext.MeterReadings.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<long> CountAsync(CancellationToken cancellationToken = default)
        => dbContext.MeterReadings.LongCountAsync(cancellationToken);
}
