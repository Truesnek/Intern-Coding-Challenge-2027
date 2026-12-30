namespace SensorCorrelation.Services;

public static class DistanceCalculator
{
    // Mean Earth radius used for the spherical distance approximation.
    private const double EarthRadiusMeters = 6_371_008.8;

    public static double CalculateDistance(
        double latitude1,
        double longitude1,
        double latitude2,
        double longitude2)
    {
        double lat1 = ToRadians(latitude1);
        double lat2 = ToRadians(latitude2);

        double deltaLat = lat2 - lat1;
        double deltaLon = ToRadians(longitude2 - longitude1);

        double sinLat = Math.Sin(deltaLat / 2);
        double sinLon = Math.Sin(deltaLon / 2);
        
        // Haversine formula for great-circle distance.
        double a = sinLat * sinLat
            + Math.Cos(lat1) * Math.Cos(lat2) * sinLon * sinLon;

        a = Math.Clamp(a, 0.0, 1.0);

        double c = 2 * Math.Atan2(
            Math.Sqrt(a),
            Math.Sqrt(1 - a)
        );

        return EarthRadiusMeters * c;
    }

    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
}