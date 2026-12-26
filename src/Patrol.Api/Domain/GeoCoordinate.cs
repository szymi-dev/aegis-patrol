namespace Patrol.Api.Domain;

public sealed record GeoCoordinate
{
    public double Latitude { get; }
    public double Longitude { get; }

    private GeoCoordinate(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }

    public static GeoCoordinate Create(double latitude, double longitude)
    {
        if (!double.IsFinite(latitude) || latitude is < -90 or > 90)
        {
            throw new DomainException("Latitude must be a finite number between -90 and 90.");
        }

        if (!double.IsFinite(longitude) || longitude is < -180 or > 180)
        {
            throw new DomainException("Longitude must be a finite number between -180 and 180.");
        }

        return new GeoCoordinate(latitude, longitude);
    }
}
