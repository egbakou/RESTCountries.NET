namespace RESTCountries.NET.DataGenerator.Building;

internal static class GeoDistance
{
    private const double EarthRadiusInKilometers = 6371;

    public static double InKilometers(double fromLatitude, double fromLongitude, double toLatitude, double toLongitude)
    {
        var latitudeSine = Math.Sin(double.DegreesToRadians(toLatitude - fromLatitude) / 2);
        var longitudeSine = Math.Sin(double.DegreesToRadians(toLongitude - fromLongitude) / 2);
        var latitudeCosines = Math.Cos(double.DegreesToRadians(fromLatitude)) * Math.Cos(double.DegreesToRadians(toLatitude));
        var haversine = (latitudeSine * latitudeSine) + (latitudeCosines * longitudeSine * longitudeSine);

        return 2 * EarthRadiusInKilometers * Math.Asin(Math.Min(1, Math.Sqrt(haversine)));
    }
}
