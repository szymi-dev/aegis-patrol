using Patrol.Api.Domain;

namespace Patrol.UnitTests;

public sealed class GeoCoordinateTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(51.21, 17.38)]
    [InlineData(-90, -180)]
    [InlineData(90, 180)]
    public void CreateWhenCoordinatesAreValidReturnsGeoCoordinate(double latitude, double longitude)
    {
        // Act
        var coordinate = GeoCoordinate.Create(latitude, longitude);

        // Assert
        Assert.Equal(latitude, coordinate.Latitude);
        Assert.Equal(longitude, coordinate.Longitude);
    }

    [Theory]
    [InlineData(-90.01, 0)]
    [InlineData(90.01, 0)]
    [InlineData(0, -180.01)]
    [InlineData(0, 180.01)]
    [InlineData(double.NaN, 0)]
    [InlineData(0, double.NaN)]
    [InlineData(double.PositiveInfinity, 0)]
    [InlineData(0, double.NegativeInfinity)]
    public void CreateWhenCoordinatesAreInvalidThrowsDomainException(double latitude, double longitude)
    {
        // Act & Assert 
        Assert.Throws<DomainException>(() => GeoCoordinate.Create(latitude, longitude));
    }
}
