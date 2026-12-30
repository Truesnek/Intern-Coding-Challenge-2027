using SensorCorrelation.Models;
using SensorCorrelation.Services;
using Xunit;

namespace SensorCorrelation.Tests;

public class SensorMatcherTests
{
    [Fact]
    public void Match_IdenticalCoordinates_ReturnsPair()
    {
        var first = new[] { Reading(1, 51.5, -114.3) };
        var second = new[] { Reading(2, 51.5, -114.3) };

        var matches = SensorMatcher.Match(first, second);

        var match = Assert.Single(matches);

        Assert.Equal(new[] { 1, 2 }, match);
    }

    [Theory]
    [InlineData(0.0005)]
    [InlineData(0.001)]
    [InlineData(0.0017)]
    public void Match_WithinMatchingDistance_ReturnsPair(
        double longitude)
    {
        var first = new[] { Reading(1, 0, 0) };
        var second = new[] { Reading(2, 0, longitude) };

        var matches = SensorMatcher.Match(first, second);

        Assert.Single(matches);
    }

    [Theory]
    [InlineData(0.0019)]
    [InlineData(0.002)]
    [InlineData(1)]
    public void Match_OutsideMatchingDistance_ReturnsNoPairs(
        double longitude)
    {
        var first = new[] { Reading(1, 0, 0) };
        var second = new[] { Reading(2, 0, longitude) };

        var matches = SensorMatcher.Match(first, second);

        Assert.Empty(matches);
    }

    [Fact]
    public void Match_MultipleMatchingReadings_PreservesAllPairs()
    {
        var first = new[]
        {
            Reading(1, 0, 0)
        };

        var second = new[]
        {
            Reading(2, 0, 0.0005),
            Reading(3, 0, 0.001),
            Reading(4, 0, 1)
        };

        var matches = SensorMatcher.Match(first, second);

        Assert.Collection(
            matches,
            match => Assert.Equal(new[] { 1, 2 }, match),
            match => Assert.Equal(new[] { 1, 3 }, match)
        );
    }

    [Fact]
    public void Match_SameIdAcrossSensors_ReturnsPair()
    {
        var first = new[] { Reading(1, 0, 0) };
        var second = new[] { Reading(1, 0, 0) };

        var matches = SensorMatcher.Match(first, second);

        var match = Assert.Single(matches);

        Assert.Equal(new[] { 1, 1 }, match);
    }

    [Fact]
    public void Match_DuplicateCoordinates_PreservesDistinctIds()
    {
        var first = new[]
        {
            Reading(1, 0, 0),
            Reading(2, 0, 0)
        };

        var second = new[]
        {
            Reading(3, 0, 0),
            Reading(4, 0, 0)
        };

        var matches = SensorMatcher.Match(first, second);

        Assert.Collection(
            matches,
            match => Assert.Equal(new[] { 1, 3 }, match),
            match => Assert.Equal(new[] { 1, 4 }, match),
            match => Assert.Equal(new[] { 2, 3 }, match),
            match => Assert.Equal(new[] { 2, 4 }, match)
        );
    }

    [Fact]
    public void Match_EmptyFirstSensor_ReturnsNoPairs()
    {
        var first = Array.Empty<SensorReading>();
        var second = new[] { Reading(1, 0, 0) };

        Assert.Empty(SensorMatcher.Match(first, second));
    }

    [Fact]
    public void Match_EmptySecondSensor_ReturnsNoPairs()
    {
        var first = new[] { Reading(1, 0, 0) };
        var second = Array.Empty<SensorReading>();

        Assert.Empty(SensorMatcher.Match(first, second));
    }

    [Fact]
    public void Match_BothSensorsEmpty_ReturnsNoPairs()
    {
        Assert.Empty(
            SensorMatcher.Match(
                Array.Empty<SensorReading>(),
                Array.Empty<SensorReading>()
            )
        );
    }

    [Fact]
    public void Match_NullFirstSensor_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => SensorMatcher.Match(
                null!,
                Array.Empty<SensorReading>()
            )
        );
    }

    [Fact]
    public void Match_NullSecondSensor_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => SensorMatcher.Match(
                Array.Empty<SensorReading>(),
                null!
            )
        );
    }

    [Fact]
    public void Match_AcrossDateLine_ReturnsPair()
    {
        var first = new[] { Reading(1, 0, 179.9995) };
        var second = new[] { Reading(2, 0, -179.9995) };

        var matches = SensorMatcher.Match(first, second);

        Assert.Single(matches);
    }

    [Fact]
    public void Match_UnsortedReadings_PreservesInputOrder()
    {
        var first = new[]
        {
            Reading(1, 0, 0)
        };

        var second = new[]
        {
            Reading(2, 0.001, 0),
            Reading(3, -0.001, 0),
            Reading(4, 45, 45),
            Reading(5, 0, 0)
        };

        var matches = SensorMatcher.Match(first, second);

        Assert.Collection(
            matches,
            match => Assert.Equal(new[] { 1, 2 }, match),
            match => Assert.Equal(new[] { 1, 3 }, match),
            match => Assert.Equal(new[] { 1, 5 }, match)
        );
    }

    [Fact]
    public void Match_SameLatitudeButDistantLongitude_ReturnsNoPairs()
    {
        var first = new[] { Reading(1, 51, 0) };
        var second = new[] { Reading(2, 51, 90) };

        var matches = SensorMatcher.Match(first, second);

        Assert.Empty(matches);
    }

    [Fact]
    public void Match_NearNorthPole_ReturnsPair()
    {
        var first = new[] { Reading(1, 89.9995, 0) };
        var second = new[] { Reading(2, 89.9995, 180) };

        var matches = SensorMatcher.Match(first, second);

        var match = Assert.Single(matches);

        Assert.Equal(new[] { 1, 2 }, match);
    }

    [Fact]
    public void Match_GeneratedReadings_MatchesBruteForceResults()
    {
        var random = new Random(42);

        var first = new List<SensorReading>();
        var second = new List<SensorReading>();

        for (int i = 0; i < 100; i++)
        {
            double latitude = random.NextDouble() * 160 - 80;
            double longitude = random.NextDouble() * 360 - 180;

            first.Add(Reading(i, latitude, longitude));

            double latitudeOffset =
                (random.NextDouble() - 0.5) * 0.006;

            double longitudeOffset =
                (random.NextDouble() - 0.5) * 0.006;

            second.Add(Reading(
                i,
                latitude + latitudeOffset,
                Math.Clamp(longitude + longitudeOffset, -180, 180)
            ));
        }

        // Compare against a brute-force search to verify that
        // latitude filtering does not exclude valid matches.
        var expected = new List<int[]>();

        foreach (var a in first)
        {
            foreach (var b in second)
            {
                double distance = DistanceCalculator.CalculateDistance(
                    a.Latitude,
                    a.Longitude,
                    b.Latitude,
                    b.Longitude
                );

                if (distance <= 200)
                {
                    expected.Add(new[] { a.Id, b.Id });
                }
            }
        }

        var actual = SensorMatcher.Match(first, second);

        Assert.NotEmpty(expected);
        Assert.Equal(expected.Count, actual.Count);

        for (int i = 0; i < expected.Count; i++)
        {
            Assert.Equal(expected[i], actual[i]);
        }
    }

    private static SensorReading Reading(
        int id,
        double latitude,
        double longitude)
    {
        return new SensorReading
        {
            Id = id,
            Latitude = latitude,
            Longitude = longitude
        };
    }
}