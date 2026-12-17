using System.Collections.Concurrent;
using Landora.Api.Mappings;
using Landora.Api.Models;

namespace Landora.Api.Services;

public sealed class TripPlanService : ITripPlanService
{
    private static readonly ConcurrentDictionary<int, TripPlan> TripPlans = new();
    private static int _nextId;

    public TripPlanDto Create(CreateTripPlanRequest request)
    {
        var tripPlan = new TripPlan
        {
            Id = Interlocked.Increment(ref _nextId),
            Name = request.Name.Trim(),
            DestinationIds = request.DestinationIds.ToArray(),
            Status = TripPlanStatus.Planned,
            Notes = request.Notes
        };

        TripPlans[tripPlan.Id] = tripPlan;
        return tripPlan.ToDto();
    }

    public TripPlanDto? GetById(int id) =>
        TripPlans.TryGetValue(id, out var tripPlan) ? tripPlan.ToDto() : null;
}
