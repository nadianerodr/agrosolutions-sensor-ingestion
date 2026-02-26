namespace AgroSolutions.Sensor.WebApi.Models.Request
{
    public class SensorDataRequest
    {
        public string PlotId { get; set; } = default!;
        public double? Humidity { get; set; }
        public double? Temperature { get; set; }
        public double? Rainfall { get; set; }
        public DateTime? Timestamp { get; set; }
    }
}
