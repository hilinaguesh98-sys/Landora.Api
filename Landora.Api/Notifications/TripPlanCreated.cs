namespace Landora.Api.Notifications;

public sealed record TripPlanCreated(
    int TripPlanId,
    Guid VisitorId,
    string VisitorName,
    string VisitorEmail,
    IReadOnlyList<string> DestinationNames,
    decimal BudgetETB,
    DateTimeOffset CreatedAt);
