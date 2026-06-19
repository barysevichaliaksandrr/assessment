using Assessment.DataProcessor.Services;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Assessment.DataProcessor.HealthChecks;

public sealed class RabbitMqHealthCheck(IRabbitMqConsumer consumer) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            consumer.IsConnected
                ? HealthCheckResult.Healthy("RabbitMQ connection is open.")
                : HealthCheckResult.Unhealthy("RabbitMQ connection is not open."));
    }
}
