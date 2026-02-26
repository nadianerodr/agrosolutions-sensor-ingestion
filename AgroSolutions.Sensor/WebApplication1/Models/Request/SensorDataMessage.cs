namespace AgroSolutions.Sensor.WebApi.Models.Request
{
    public record SensorDataMessage(
        string PlotId,
        double Humidity,
        double Temperature,
        double Rainfall,
        DateTime Timestamp
    );
}
