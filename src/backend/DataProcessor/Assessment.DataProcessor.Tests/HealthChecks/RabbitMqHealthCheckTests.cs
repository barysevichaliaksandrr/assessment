using Assessment.DataProcessor.HealthChecks;
using Assessment.DataProcessor.Services;
using FluentAssertions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Moq;

namespace Assessment.DataProcessor.Tests.HealthChecks;

public class RabbitMqHealthCheckTests
{
    [Fact]
    public async Task CheckHealthAsync_ReturnsHealthy_WhenConsumerIsConnected()
    {
        var consumer = new Mock<IRabbitMqConsumer>();
        consumer.SetupGet(c => c.IsConnected).Returns(true);

        var healthCheck = new RabbitMqHealthCheck(consumer.Object);

        var result = await healthCheck.CheckHealthAsync(new HealthCheckContext());

        result.Status.Should().Be(HealthStatus.Healthy);
    }

    [Fact]
    public async Task CheckHealthAsync_ReturnsUnhealthy_WhenConsumerIsNotConnected()
    {
        var consumer = new Mock<IRabbitMqConsumer>();
        consumer.SetupGet(c => c.IsConnected).Returns(false);

        var healthCheck = new RabbitMqHealthCheck(consumer.Object);

        var result = await healthCheck.CheckHealthAsync(new HealthCheckContext());

        result.Status.Should().Be(HealthStatus.Unhealthy);
    }
}
