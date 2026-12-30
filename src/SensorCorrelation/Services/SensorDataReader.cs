using System.Globalization;
using System.Text.Json;
using SensorCorrelation.Models;

namespace SensorCorrelation.Services;

public static class SensorDataReader
{
    public static List<SensorReading> Read(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        return Path.GetExtension(filePath).ToLowerInvariant() switch
        {
            ".csv" => ReadCsv(filePath),
            ".json" => ReadJson(filePath),
            _ => throw new FormatException("Unsupported file format.")
        };
    }

    private static List<SensorReading> ReadCsv(string filePath)
    {
        using var reader = new StreamReader(filePath);

        string? header = reader.ReadLine();

        if (header is null ||
            !header.Trim().Equals(
                "id,latitude,longitude",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new FormatException("Invalid CSV header.");
        }

        var readings = new List<SensorReading>();
        int lineNumber = 1;

        while (reader.ReadLine() is string line)
        {
            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] fields = line.Split(',');

            if (fields.Length != 3 ||
                !int.TryParse(
                    fields[0],
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out int id) ||
                !double.TryParse(
                    fields[1],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double latitude) ||
                !double.TryParse(
                    fields[2],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double longitude))
            {
                throw new FormatException(
                    $"Invalid CSV record at line {lineNumber}."
                );
            }

            readings.Add(new SensorReading
            {
                Id = id,
                Latitude = latitude,
                Longitude = longitude
            });
        }

        return readings;
    }

    private static List<SensorReading> ReadJson(string filePath)
    {
        string json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<List<SensorReading>>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        ) ?? throw new FormatException("Invalid JSON dataset.");
    }

    public static List<SensorReading> FilterInvalidReadings(
        IReadOnlyList<SensorReading> readings,
        TextWriter warnings)
    {
        ArgumentNullException.ThrowIfNull(readings);
        ArgumentNullException.ThrowIfNull(warnings);

        var validReadings = new List<SensorReading>();
        var ids = new HashSet<int>();

        foreach (var reading in readings)
        {
            if (reading is null)
                throw new FormatException("Dataset contains a null reading.");

            if (!ids.Add(reading.Id))
                throw new FormatException($"Duplicate ID: {reading.Id}.");

            if (!double.IsFinite(reading.Latitude) ||
                !double.IsFinite(reading.Longitude) ||
                reading.Latitude < -90 ||
                reading.Latitude > 90 ||
                reading.Longitude < -180 ||
                reading.Longitude > 180)
            {
                warnings.WriteLine(
                    $"Skipping ID {reading.Id}: invalid coordinates."
                );

                continue;
            }

            validReadings.Add(reading);
        }

        return validReadings;
    }
}