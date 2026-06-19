namespace Assessment.DataProcessor.Services;

public interface IRabbitMqConsumer
{
    bool IsConnected { get; }

    Task StartConsumingAsync(CancellationToken cancellationToken = default);
}
