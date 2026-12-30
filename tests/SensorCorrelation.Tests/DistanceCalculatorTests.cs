using SensorCorrelation.Services;
using Xunit;

namespace SensorCorrelation.Tests;

public class DistanceCalculatorTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(51.0447, -114.0719)]
    [InlineData(-45, 120)]
    [InlineData(90, 180)]
    public void CalculateDistance_SameCoordinates_ReturnsZero(
        double latitude,
        double longitude)
    {
        double distance = DistanceCalculator.CalculateDistance(
            latitude,
            longitude,
            latitude,
            longitude
        );

        Assert.Equal(0.0, distance);
    }

    [Theory]
    [InlineData(0, 0, 0, 1, 111195.08)]
    [InlineData(0, 0, 1, 0, 111195.08)]
    [InlineData(0, 0, 0, 0.001, 111.195)]
    [InlineData(0, 0, 0, 0.002, 222.390)]
    public void CalculateDistance_KnownCoordinates_ReturnsExpectedDistance(
        double latitude1,
        double longitude1,
        double latitude2,
        double longitude2,
        double expected)
    {
        double distance = DistanceCalculator.CalculateDistance(
            latitude1,
            longitude1,
            latitude2,
            longitude2
        );

        Assert.InRange(
            distance,
            expected - 0.01,
            expected + 0.01
        );
    }

    [Fact]
    public void CalculateDistance_ReversedCoordinates_ReturnsSameDistance()
    {
        double forward = DistanceCalculator.CalculateDistance(
            51.0447, -114.0719,
            53.5461, -113.4938
        );

        double reverse = DistanceCalculator.CalculateDistance(
            53.5461, -113.4938,
            51.0447, -114.0719
        );

        Assert.Equal(forward, reverse, 8);
    }

    [Fact]
    public void CalculateDistance_AcrossDateLine_ReturnsShorterDistance()
    {
        double distance = DistanceCalculator.CalculateDistance(
            0, 179.9995,
            0, -179.9995
        );

        Assert.InRange(distance, 111.18, 111.21);
    }

    [Fact]
    public void CalculateDistance_AtNorthPole_ReturnsZero()
    {
        double distance = DistanceCalculator.CalculateDistance(
            90, 0,
            90, 180
        );

        Assert.InRange(distance, 0, 0.000001);
    }

    [Fact]
    public void CalculateDistance_AntipodalCoordinates_ReturnsHalfCircumference()
    {
        double distance = DistanceCalculator.CalculateDistance(
            0, 0,
            0, 180
        );

        Assert.InRange(
            distance,
            20_015_114,
            20_015_115
        );
    }
}