using AgroSolutions.Sensor.WebApi.Interfaces;
using AgroSolutions.Sensor.WebApi.Models.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgroSolutions.Sensor.WebApi.Controllers
{
    [ApiController]
    [Route("api/sensor-data")]
    public class SensorDataController : ControllerBase
    {
        private readonly ISensorQueuePublisher _publisher;

        public SensorDataController(ISensorQueuePublisher publisher)
        {
            _publisher = publisher;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SensorDataRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.PlotId))
                return BadRequest("plotId é obrigatório.");

            if (req.Humidity is null || req.Temperature is null || req.Rainfall is null)
                return BadRequest("humidity, temperature e rainfall são obrigatórios.");

            var msg = new SensorDataMessage(
                req.PlotId,
                req.Humidity.Value,
                req.Temperature.Value,
                req.Rainfall.Value,
                req.Timestamp ?? DateTime.UtcNow
            );

            await _publisher.PublishAsync(msg, ct);

            return Ok(new { ok = true, published = msg });
        }
    }
}
