using System.Collections.Concurrent;
using Landora.Api.Mappings;
using Landora.Api.Models;

namespace Landora.Api.Services;

public sealed class TripPlanService : ITripPlanService
{
    private static readonly ConcurrentDictionary<int, TripPlan> TripPlans = new();
    private static int _nextId;
    private readonly IDestinationService _destinationService;

    public TripPlanService(IDestinationService destinationService)
    {
        _destinationService = destinationService;
    }

    public Result<TripPlan> Create(CreateTripPlanRequest request)
    {
        var destinations = new List<DestinationDto>();
        foreach (var destinationId in request.DestinationIds.Distinct())
        {
            var destination = _destinationService.GetById(destinationId);
            if (destination is null)
            {
                return Result<TripPlan>.Failure(Error.DestinationNotFound(destinationId));
            }

            if (!destination.IsAvailable)
            {
                return Result<TripPlan>.Failure(Error.DestinationUnavailable(destinationId));
            }

            destinations.Add(destination);
        }

        if (!IsValidAmount(request.BudgetETB))
        {
            return Result<TripPlan>.Failure(
                Error.AmountInvalid("BudgetETB must be positive and have no more than two decimal places."));
        }

        var entryFeeTotal = destinations.Sum(destination => destination.EntryFeeETB ?? 0m);
        if (request.BudgetETB < entryFeeTotal)
        {
            return Result<TripPlan>.Failure(
                Error.AmountInvalid("BudgetETB must cover the selected destinations' known entry fees."));
        }

        var tripPlan = new TripPlan
        {
            Id = Interlocked.Increment(ref _nextId),
            Name = request.Name.Trim(),
            DestinationIds = request.DestinationIds.ToArray(),
            DurationDays = request.DurationDays,
            VisitorContact = request.VisitorContact,
            BudgetETB = request.BudgetETB,
            Status = TripPlanStatus.Planned,
            Notes = request.Notes
        };

        TripPlans[tripPlan.Id] = tripPlan;
        return Result<TripPlan>.Success(tripPlan);
    }

    public TripPlanDto? GetById(int id) =>
        TripPlans.TryGetValue(id, out var tripPlan) ? tripPlan.ToDto() : null;

    private static bool IsValidAmount(decimal amount)
    {
        var scale = (decimal.GetBits(amount)[3] >> 16) & 0x7F;
        return amount > 0 && scale <= 2;
    }
}
