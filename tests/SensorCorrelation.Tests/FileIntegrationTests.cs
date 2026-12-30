using System.Text.Json;
using SensorCorrelation.Services;
using Xunit;

namespace SensorCorrelation.Tests;

public class FileIntegrationTests
{
    [Fact]
    public void Correlate_ValidSensorFiles_ProducesExpectedPairs()
    {
        string directory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString()
        );

        Directory.CreateDirectory(directory);

        try
        {
            string csvPath = Path.Combine(directory, "sensor1.csv");
            string jsonPath = Path.Combine(directory, "sensor2.json");
            string outputPath = Path.Combine(directory, "output.json");

            File.WriteAllText(csvPath, """
                id,latitude,longitude
                1,0,0
                2,45,45
                3,100,200
                """);

            File.WriteAllText(jsonPath, """
                [
                    {"id": 1, "latitude": 0, "longitude": 0.001},
                    {"id": 2, "latitude": 0, "longitude": 0.0015},
                    {"id": 3, "latitude": 60, "longitude": 60},
                    {"id": 4, "latitude": 100, "longitude": 200}
                ]
                """);

            using var warnings = new StringWriter();

            var first = SensorDataReader.FilterInvalidReadings(
                SensorDataReader.Read(csvPath),
                warnings
            );

            var second = SensorDataReader.FilterInvalidReadings(
                SensorDataReader.Read(jsonPath),
                warnings
            );

            var matches = SensorMatcher.Match(first, second);

            File.WriteAllText(
                outputPath,
                JsonSerializer.Serialize(matches)
            );

            var result = JsonSerializer.Deserialize<int[][]>(
                File.ReadAllText(outputPath)
            );

            Assert.NotNull(result);

            Assert.Collection(
                result,
                pair => Assert.Equal(new[] { 1, 1 }, pair),
                pair => Assert.Equal(new[] { 1, 2 }, pair)
            );

            Assert.Contains("Skipping ID 3", warnings.ToString());
            Assert.Contains("Skipping ID 4", warnings.ToString());
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void Correlate_NoMatchingReadings_ProducesEmptyArray()
    {
        string directory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString()
        );

        Directory.CreateDirectory(directory);

        try
        {
            string csvPath = Path.Combine(directory, "sensor1.csv");
            string jsonPath = Path.Combine(directory, "sensor2.json");

            File.WriteAllText(
                csvPath,
                "id,latitude,longitude\n1,0,0"
            );

            File.WriteAllText(jsonPath, """
                [{"id": 2, "latitude": 45, "longitude": 45}]
                """);

            using var warnings = new StringWriter();

            var first = SensorDataReader.FilterInvalidReadings(
                SensorDataReader.Read(csvPath),
                warnings
            );

            var second = SensorDataReader.FilterInvalidReadings(
                SensorDataReader.Read(jsonPath),
                warnings
            );

            var matches = SensorMatcher.Match(first, second);

            Assert.Empty(matches);
            Assert.Equal("[]", JsonSerializer.Serialize(matches));
            Assert.Empty(warnings.ToString());
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }
}