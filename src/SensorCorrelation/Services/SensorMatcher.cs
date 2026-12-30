using SensorCorrelation.Models;

namespace SensorCorrelation.Services;

public static class SensorMatcher
{
    private const double SensorAccuracyMeters = 100;

    private const double MatchingDistanceMeters =
        2 * SensorAccuracyMeters;

    // Conservative conversion to avoid excluding valid candidates.
    private const double MetersPerLatitudeDegree = 110_000;

    public static List<int[]> Match(
        IReadOnlyList<SensorReading> firstSensor,
        IReadOnlyList<SensorReading> secondSensor)
    {
        ArgumentNullException.ThrowIfNull(firstSensor);
        ArgumentNullException.ThrowIfNull(secondSensor);

        var matches = new List<int[]>();

        if (firstSensor.Count == 0 || secondSensor.Count == 0)
            return matches;

        var sortedReadings = secondSensor
            .Select((reading, index) => (Reading: reading, Index: index))
            .OrderBy(item => item.Reading.Latitude)
            .ToArray();

        double latitudeRange =
            MatchingDistanceMeters / MetersPerLatitudeDegree;

        foreach (var first in firstSensor)
        {
            double minLatitude = first.Latitude - latitudeRange;
            double maxLatitude = first.Latitude + latitudeRange;

            int start = FindStartIndex(sortedReadings, minLatitude);

            var matchingIndices = new List<int>();

            for (int i = start; i < sortedReadings.Length; i++)
            {
                var second = sortedReadings[i].Reading;

                if (second.Latitude > maxLatitude)
                    break;

                double distance = DistanceCalculator.CalculateDistance(
                    first.Latitude,
                    first.Longitude,
                    second.Latitude,
                    second.Longitude
                );

                if (distance <= MatchingDistanceMeters)
                {
                    matchingIndices.Add(sortedReadings[i].Index);
                }
            }

            // Preserve the original input order in the output.
            matchingIndices.Sort();

            foreach (int index in matchingIndices)
            {
                matches.Add(new[] {
                    first.Id,
                    secondSensor[index].Id
                });
            }
        }

        return matches;
    }

    private static int FindStartIndex(
        (SensorReading Reading, int Index)[] readings,
        double minLatitude)
    {
        int left = 0;
        int right = readings.Length;

        while (left < right)
        {
            int mid = left + (right - left) / 2;

            if (readings[mid].Reading.Latitude < minLatitude)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}