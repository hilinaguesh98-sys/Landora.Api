namespace Landora.Api.Models;

public enum TripPlanStatus
{
    Planned,
    Confirmed
}

public sealed class TripPlan
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required IReadOnlyList<int> DestinationIds { get; init; }
    public TripPlanStatus Status { get; init; }
    public string? Notes { get; init; }
}
