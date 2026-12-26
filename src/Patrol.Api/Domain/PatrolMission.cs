namespace Patrol.Api.Domain;

public sealed class PatrolMission
{
    private PatrolMission()
    {

    }

    public const int MinCheckpoints = 2;
    public const int MaxCheckpoints = 50;
    public const int MinBatteryPercent = 0;
    public const int MaxBatteryPercent = 100;
    public const int MinStartBatteryPercent = 20;
    public const int MaxAbortReasonLength = 500;

    private readonly List<GeoCoordinate> _checkpoints = [];

    public Guid Id { get; private set; }
    public Guid SiteId { get; private set; }
    public Guid DroneId { get; private set; }
    public PatrolStatus PatrolStatus { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? StartedAtUtc { get; private set; }
    public DateTimeOffset? EndedAtUtc { get; private set; }
    public string? AbortReason { get; private set; }

    public IReadOnlyList<GeoCoordinate> Checkpoints => _checkpoints.AsReadOnly();

    public void Start(int droneBatteryPercent, DateTimeOffset startedAtUtc)
    {
        if (PatrolStatus != PatrolStatus.Scheduled)
        {
            throw new DomainException("Mission can only be started if it is in Scheduled status.");
        }

        if (droneBatteryPercent < MinBatteryPercent || droneBatteryPercent > MaxBatteryPercent)
        {
            throw new DomainException($"Battery percent must be between {MinBatteryPercent} and {MaxBatteryPercent}. Provided value: {droneBatteryPercent}");
        }

        if (droneBatteryPercent < MinStartBatteryPercent)
        {
            throw new DomainException($"Battery percent must be at least {MinStartBatteryPercent} to start the mission. Provided value: {droneBatteryPercent}");
        }

        PatrolStatus = PatrolStatus.InProgress;
        StartedAtUtc = startedAtUtc;
    }

    public void Complete(DateTimeOffset endedAtUtc)
    {
        if (PatrolStatus != PatrolStatus.InProgress)
        {
            throw new DomainException("Mission can only be completed if it is in InProgress status.");
        }

        PatrolStatus = PatrolStatus.Completed;
        EndedAtUtc = endedAtUtc;
    }

    public void Abort(string reason, DateTimeOffset endedAtUtc)
    {
        if (PatrolStatus != PatrolStatus.Scheduled && PatrolStatus != PatrolStatus.InProgress)
        {
            throw new DomainException("Mission can only be aborted if it is in Scheduled or InProgress status.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("Abort reason cannot be null or whitespace.");
        }

        var trimmedReason = reason.Trim();

        if (trimmedReason.Length > MaxAbortReasonLength)
        {
            throw new DomainException($"Abort reason cannot exceed {MaxAbortReasonLength} characters. Provided length: {trimmedReason.Length}");
        }

        PatrolStatus = PatrolStatus.Aborted;
        AbortReason = reason;
        EndedAtUtc = endedAtUtc;
    }

    public static PatrolMission Schedule(Guid siteId, Guid droneId, IEnumerable<GeoCoordinate> checkpoints, DateTimeOffset createdAtUtc)
    {
        if (siteId == Guid.Empty)
        {
            throw new DomainException("Site ID cannot be empty.");
        }

        if (droneId == Guid.Empty)
        {
            throw new DomainException("Drone ID cannot be empty.");
        }

        if (checkpoints == null)
        {
            throw new DomainException("Checkpoints cannot be null or empty.");
        }

        var checkpointList = checkpoints.Take(MaxCheckpoints + 1).ToList();

        if (checkpointList.Count < MinCheckpoints || checkpointList.Count > MaxCheckpoints)
        {
            throw new DomainException(
                $"Patrol mission must contain between {MinCheckpoints} and {MaxCheckpoints} checkpoints.");
        }

        if (checkpointList.Exists(c => c is null))
        {
            throw new DomainException("Checkpoints cannot contain null values.");
        }

        var mission = new PatrolMission
        {
            Id = Guid.CreateVersion7(createdAtUtc),
            SiteId = siteId,
            DroneId = droneId,
            PatrolStatus = PatrolStatus.Scheduled,
            CreatedAtUtc = createdAtUtc
        };

        mission._checkpoints.AddRange(checkpointList);
        return mission;
    }
}
