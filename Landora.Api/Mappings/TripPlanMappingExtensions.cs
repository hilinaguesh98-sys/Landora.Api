using Landora.Api.Models;

namespace Landora.Api.Mappings;

public static class TripPlanMappingExtensions
{
    public static TripPlanDto ToDto(this TripPlan tripPlan) =>
        new(
            tripPlan.Id,
            tripPlan.Name,
            tripPlan.DestinationIds,
            tripPlan.Status,
            tripPlan.Notes);
}
