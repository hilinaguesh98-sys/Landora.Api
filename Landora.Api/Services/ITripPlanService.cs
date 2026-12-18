using Landora.Api.Models;

namespace Landora.Api.Services;

public interface ITripPlanService
{
    Result<TripPlan> Create(CreateTripPlanRequest request, Guid ownerId);
    TripPlanDto? GetById(int id);
}
