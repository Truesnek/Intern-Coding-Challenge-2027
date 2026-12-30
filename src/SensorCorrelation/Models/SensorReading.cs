namespace SensorCorrelation.Models;

public sealed class SensorReading
{
    public required int Id { get; init; }

    public required double Latitude { get; init; }

    public required double Longitude { get; init; }
}