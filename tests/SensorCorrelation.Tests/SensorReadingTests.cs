using System.Text.Json;
using SensorCorrelation.Models;
using Xunit;

namespace SensorCorrelation.Tests;

public class SensorReadingTests
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [Fact]
    public void Deserialize_ValidJson_ReturnsSensorReading()
    {
        const string json = """
        {
            "id": 46,
            "latitude": 51.55658416939388,
            "longitude": -114.3950877437552
        }
        """;

        var reading = JsonSerializer.Deserialize<SensorReading>(
            json, Options);

        Assert.NotNull(reading);
        Assert.Equal(46, reading.Id);
        Assert.Equal(51.55658416939388, reading.Latitude);
        Assert.Equal(-114.3950877437552, reading.Longitude);
    }

    [Theory]
    [InlineData("""{"latitude": 51.5, "longitude": -114.3}""")]
    [InlineData("""{"id": 46, "longitude": -114.3}""")]
    [InlineData("""{"id": 46, "latitude": 51.5}""")]
    [InlineData("""{}""")]
    public void Deserialize_MissingRequiredField_ThrowsException(
        string json)
    {
        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<SensorReading>(json, Options));
    }

    [Theory]
    [InlineData("""{"id": null, "latitude": 51.5, "longitude": -114.3}""")]
    [InlineData("""{"id": 46, "latitude": null, "longitude": -114.3}""")]
    [InlineData("""{"id": 46, "latitude": 51.5, "longitude": null}""")]
    public void Deserialize_NullRequiredField_ThrowsException(
        string json)
    {
        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<SensorReading>(json, Options));
    }

    [Theory]
    [InlineData("""{"id": "invalid", "latitude": 51.5, "longitude": -114.3}""")]
    [InlineData("""{"id": 46, "latitude": "invalid", "longitude": -114.3}""")]
    [InlineData("""{"id": 46, "latitude": 51.5, "longitude": "invalid"}""")]
    public void Deserialize_InvalidFieldType_ThrowsException(
        string json)
    {
        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<SensorReading>(json, Options));
    }

    [Fact]
    public void Deserialize_ZeroValues_ReturnsSensorReading()
    {
        const string json = """
        {
            "id": 0,
            "latitude": 0,
            "longitude": 0
        }
        """;

        var reading = JsonSerializer.Deserialize<SensorReading>(
            json, Options);

        Assert.NotNull(reading);
        Assert.Equal(0, reading.Id);
        Assert.Equal(0.0, reading.Latitude);
        Assert.Equal(0.0, reading.Longitude);
    }
}