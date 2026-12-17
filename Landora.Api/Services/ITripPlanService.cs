using Landora.Api.Models;

namespace Landora.Api.Services;

public interface ITripPlanService
{
    TripPlanDto Create(CreateTripPlanRequest request);
    TripPlanDto? GetById(int id);
}
