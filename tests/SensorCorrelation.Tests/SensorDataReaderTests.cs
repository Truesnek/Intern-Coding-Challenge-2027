using System.Text.Json;
using SensorCorrelation.Models;
using SensorCorrelation.Services;
using Xunit;

namespace SensorCorrelation.Tests;

public class SensorDataReaderTests
{
    [Theory]
    [InlineData(".csv", """
        id,latitude,longitude
        1,51.5,-114.3
        2,45.5,-100.2
        """)]
    [InlineData(".json", """
        [
            {"id": 1, "latitude": 51.5, "longitude": -114.3},
            {"id": 2, "latitude": 45.5, "longitude": -100.2}
        ]
        """)]
    public void Read_ValidFile_ReturnsSensorReadings(
        string extension,
        string content)
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}{extension}"
        );

        try
        {
            File.WriteAllText(path, content);

            var readings = SensorDataReader.Read(path);

            Assert.Equal(2, readings.Count);

            Assert.Equal(1, readings[0].Id);
            Assert.Equal(51.5, readings[0].Latitude);
            Assert.Equal(-114.3, readings[0].Longitude);

            Assert.Equal(2, readings[1].Id);
            Assert.Equal(45.5, readings[1].Latitude);
            Assert.Equal(-100.2, readings[1].Longitude);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData(".csv", "id,latitude,longitude")]
    [InlineData(".json", "[]")]
    public void Read_EmptyDataset_ReturnsEmptyList(
        string extension,
        string content)
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}{extension}"
        );

        try
        {
            File.WriteAllText(path, content);

            var readings = SensorDataReader.Read(path);

            Assert.Empty(readings);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData(".csv", "id,latitude,longitude\n1,100,200")]
    [InlineData(".json", """
        [{"id": 1, "latitude": 100, "longitude": 200}]
        """)]
    public void Read_InvalidCoordinates_PreservesReading(
        string extension,
        string content)
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}{extension}"
        );

        try
        {
            File.WriteAllText(path, content);

            var reading = Assert.Single(
                SensorDataReader.Read(path)
            );

            Assert.Equal(1, reading.Id);
            Assert.Equal(100, reading.Latitude);
            Assert.Equal(200, reading.Longitude);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Read_UnsupportedFormat_ThrowsFormatException()
    {
        Assert.Throws<FormatException>(
            () => SensorDataReader.Read("data.txt")
        );
    }

    [Theory]
    [InlineData(".csv")]
    [InlineData(".json")]
    public void Read_MissingFile_ThrowsFileNotFoundException(
        string extension)
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}{extension}"
        );

        Assert.Throws<FileNotFoundException>(
            () => SensorDataReader.Read(path)
        );
    }

    [Fact]
    public void Read_UppercaseExtension_ReturnsReadings()
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.CSV"
        );

        try
        {
            File.WriteAllText(
                path,
                "id,latitude,longitude\n1,51.5,-114.3"
            );

            Assert.Single(SensorDataReader.Read(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Read_NullPath_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => SensorDataReader.Read(null!)
        );
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Read_EmptyPath_ThrowsArgumentException(
        string path)
    {
        Assert.Throws<ArgumentException>(
            () => SensorDataReader.Read(path)
        );
    }

    [Theory]
    [InlineData("wrong,latitude,longitude\n1,0,0")]
    [InlineData("id,latitude,longitude\n1,0")]
    [InlineData("id,latitude,longitude\n1,0,0,0")]
    [InlineData("id,latitude,longitude\nabc,0,0")]
    [InlineData("id,latitude,longitude\n1,abc,0")]
    [InlineData("id,latitude,longitude\n1,0,abc")]
    public void Read_InvalidCsv_ThrowsFormatException(
        string content)
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.csv"
        );

        try
        {
            File.WriteAllText(path, content);

            Assert.Throws<FormatException>(
                () => SensorDataReader.Read(path)
            );
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData("[")]
    [InlineData("{}")]
    [InlineData("[{\"id\":1,\"latitude\":0}]")]
    [InlineData("[{\"id\":1,\"longitude\":0}]")]
    [InlineData("[{\"latitude\":0,\"longitude\":0}]")]
    public void Read_InvalidJson_ThrowsJsonException(
        string content)
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.json"
        );

        try
        {
            File.WriteAllText(path, content);

            Assert.Throws<JsonException>(
                () => SensorDataReader.Read(path)
            );
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData(91, 0)]
    [InlineData(-91, 0)]
    [InlineData(0, 181)]
    [InlineData(0, -181)]
    [InlineData(double.NaN, 0)]
    [InlineData(0, double.NaN)]
    [InlineData(double.PositiveInfinity, 0)]
    [InlineData(0, double.NegativeInfinity)]
    public void FilterInvalidReadings_InvalidCoordinates_SkipsReading(
        double latitude,
        double longitude)
    {
        var readings = new[]
        {
            new SensorReading
            {
                Id = 1,
                Latitude = latitude,
                Longitude = longitude
            }
        };

        using var warnings = new StringWriter();

        var result = SensorDataReader.FilterInvalidReadings(
            readings,
            warnings
        );

        Assert.Empty(result);
        Assert.Contains("Skipping ID 1", warnings.ToString());
    }

    [Theory]
    [InlineData(90, 180)]
    [InlineData(-90, -180)]
    [InlineData(0, 0)]
    [InlineData(51.0447, -114.0719)]
    public void FilterInvalidReadings_ValidCoordinates_PreservesReading(
        double latitude,
        double longitude)
    {
        var reading = new SensorReading
        {
            Id = 1,
            Latitude = latitude,
            Longitude = longitude
        };

        using var warnings = new StringWriter();

        var result = SensorDataReader.FilterInvalidReadings(
            new[] { reading },
            warnings
        );

        Assert.Same(reading, Assert.Single(result));
        Assert.Empty(warnings.ToString());
    }

    [Fact]
    public void FilterInvalidReadings_DuplicateIds_ThrowsFormatException()
    {
        var readings = new[]
        {
            new SensorReading
            {
                Id = 1,
                Latitude = 0,
                Longitude = 0
            },
            new SensorReading
            {
                Id = 1,
                Latitude = 10,
                Longitude = 10
            }
        };

        using var warnings = new StringWriter();

        Assert.Throws<FormatException>(
            () => SensorDataReader.FilterInvalidReadings(
                readings,
                warnings
            )
        );
    }
}