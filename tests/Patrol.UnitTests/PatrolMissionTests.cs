using Patrol.Api.Domain;

namespace Patrol.UnitTests;

public sealed class PatrolMissionTests
{
    private static readonly DateTimeOffset BaseTime = new(2026, 12, 26, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void ScheduleWhenDataIsValidCreatesScheduledMission()
    {
        // Arrange
        var siteId = Guid.NewGuid();
        var droneId = Guid.NewGuid();
        var checkpoints = CreateCheckpoints(2);

        // Act
        var mission = PatrolMission.Schedule(siteId, droneId, checkpoints, BaseTime);

        // Assert
        Assert.NotEqual(Guid.Empty, mission.Id);
        Assert.Equal(siteId, mission.SiteId);
        Assert.Equal(droneId, mission.DroneId);
        Assert.Equal(PatrolStatus.Scheduled, mission.PatrolStatus);
        Assert.Equal(BaseTime, mission.CreatedAtUtc);
        Assert.Null(mission.StartedAtUtc);
        Assert.Null(mission.EndedAtUtc);
        Assert.Equal(2, mission.Checkpoints.Count);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(19)]
    [InlineData(101)]
    public void StartWhenBatteryIsInvalidOrBelowMinimumThrowsDomainException(int batteryPercent)
    {
        // Arrange
        var mission = CreateScheduledMission();

        // Act & Assert
        Assert.Throws<DomainException>(() => mission.Start(batteryPercent, BaseTime.AddMinutes(5)));
    }

    // --- Metody pomocnicze (Helpery), żeby nie powtarzać kodu w każdym teście ---

    private static PatrolMission CreateScheduledMission() =>
        PatrolMission.Schedule(Guid.NewGuid(), Guid.NewGuid(), CreateCheckpoints(2), BaseTime);

    private static List<GeoCoordinate> CreateCheckpoints(int count) =>
        Enumerable.Range(0, count)
            .Select(i => GeoCoordinate.Create(51.0 + i * 0.001, 17.0 + i * 0.001))
            .ToList();
}