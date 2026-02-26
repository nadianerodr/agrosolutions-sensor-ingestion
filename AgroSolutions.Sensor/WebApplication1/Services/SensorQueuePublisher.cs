using AgroSolutions.Sensor.WebApi.Interfaces;
using AgroSolutions.Sensor.WebApi.Models.Request;
using Amazon.SQS.Model;
using Amazon.SQS;
using System.Text.Json;

namespace AgroSolutions.Sensor.WebApi.Services
{
    public class SensorQueuePublisher : ISensorQueuePublisher
    {
        private readonly IAmazonSQS _sqs;
        private readonly IConfiguration _config;

        public SensorQueuePublisher(IAmazonSQS sqs, IConfiguration config)
        {
            _sqs = sqs;
            _config = config;
        }

        public async Task PublishAsync(SensorDataMessage message, CancellationToken ct = default)
        {
            var aws = _config.GetSection("Aws");
            var queueName = aws["QueueName"] ?? "sensor-data";

            var queueUrl = (await _sqs.GetQueueUrlAsync(queueName, ct)).QueueUrl;

            await _sqs.SendMessageAsync(new SendMessageRequest
            {
                QueueUrl = queueUrl,
                MessageBody = JsonSerializer.Serialize(message)
            }, ct);
        }
    }
}
