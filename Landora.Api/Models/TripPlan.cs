using Landora.Api.Validation;

namespace Landora.Api.Models;

public enum TripPlanStatus
{
    Planned,
    Confirmed
}

public sealed class TripPlan
{
    public int Id { get; init; }
    public required Guid OwnerId { get; init; }
    public required string Name { get; init; }
    public required IReadOnlyList<int> DestinationIds { get; init; }
    public int DurationDays { get; init; }
    public required string VisitorContact { get; init; }

    [EtbAmount]
    public decimal BudgetETB { get; init; }

    public TripPlanStatus Status { get; init; }
    public string? Notes { get; init; }
}
