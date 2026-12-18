using Landora.Api.Models;

namespace Landora.Api.Mappings;

public static class TripPlanMappingExtensions
{
    public static TripPlanDto ToDto(this TripPlan tripPlan) =>
        new(
            tripPlan.Id,
            tripPlan.OwnerId,
            tripPlan.Name,
            tripPlan.DestinationIds,
            tripPlan.DurationDays,
            tripPlan.VisitorContact,
            tripPlan.BudgetETB,
            tripPlan.Status,
            tripPlan.Notes);
}
