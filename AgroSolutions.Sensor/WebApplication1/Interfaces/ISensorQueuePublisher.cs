using AgroSolutions.Sensor.WebApi.Models.Request;

namespace AgroSolutions.Sensor.WebApi.Interfaces
{
    public interface ISensorQueuePublisher
    {
        Task PublishAsync(SensorDataMessage message, CancellationToken ct = default);
    }
}
