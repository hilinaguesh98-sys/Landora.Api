namespace Landora.Api.Models;

public sealed record TripPlanDto(
    int Id,
    Guid OwnerId,
    string Name,
    IReadOnlyList<int> DestinationIds,
    int DurationDays,
    string VisitorContact,
    decimal BudgetETB,
    TripPlanStatus Status,
    string? Notes);
