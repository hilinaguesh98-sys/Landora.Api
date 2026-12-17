namespace Landora.Api.Models;

public sealed record TripPlanDto(
    int Id,
    string Name,
    IReadOnlyList<int> DestinationIds,
    TripPlanStatus Status,
    string? Notes);
