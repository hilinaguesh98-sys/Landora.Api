using System.Collections.Concurrent;
using Landora.Api.Mappings;
using Landora.Api.Models;
using Landora.Api.Notifications;
using Landora.Api.Services;

namespace Landora.Api.Services;

public sealed class TripPlanService : ITripPlanService
{
    private static readonly ConcurrentDictionary<int, TripPlan> TripPlans = new();
    private static int _nextId;
    private readonly IDestinationService _destinationService;
    private readonly IUserStore _userStore;
    private readonly ITripPlanEventPublisher _eventPublisher;
    private readonly ILogger<TripPlanService> _logger;

    public TripPlanService(
        IDestinationService destinationService,
        IUserStore userStore,
        ITripPlanEventPublisher eventPublisher,
        ILogger<TripPlanService> logger)
    {
        _destinationService = destinationService;
        _userStore = userStore;
        _eventPublisher = eventPublisher;
        _logger = logger;
        SeedTripPlan(
            1,
            InMemoryUserStore.VisitorOneId,
            "Hana's Historic North",
            [1, 2],
            "0912345678");
        SeedTripPlan(
            2,
            InMemoryUserStore.VisitorTwoId,
            "Marie's Nature Tour",
            [3, 4],
            "0712345678");
    }

    private void SeedTripPlan(
        int id,
        Guid ownerId,
        string name,
        IReadOnlyList<int> destinationIds,
        string visitorContact)
    {
        if (!TripPlans.TryAdd(id, new TripPlan
            {
                Id = id,
                OwnerId = ownerId,
                Name = name,
                DestinationIds = destinationIds,
                DurationDays = 5,
                VisitorContact = visitorContact,
                BudgetETB = 1000m,
                Status = TripPlanStatus.Planned,
                Notes = "Seeded private trip plan."
            }))
        {
            return;
        }

        if (_nextId < id)
        {
            Interlocked.Exchange(ref _nextId, id);
        }
    }

    public Result<TripPlan> Create(CreateTripPlanRequest request, Guid ownerId)
    {
        _logger.LogDebug(
            "Creating trip plan {TripPlanName} with {DestinationCount} destinations",
            request.Name,
            request.DestinationIds.Count);

        var destinations = new List<DestinationDto>();
        foreach (var destinationId in request.DestinationIds.Distinct())
        {
            var destination = _destinationService.GetById(destinationId);
            if (destination is null)
            {
                _logger.LogWarning(
                    "Trip plan rejected because destination {DestinationId} was not found",
                    destinationId);
                return Result<TripPlan>.Failure(Error.DestinationNotFound(destinationId));
            }

            if (!destination.IsAvailable)
            {
                _logger.LogWarning(
                    "Trip plan rejected because destination {DestinationId} is unavailable",
                    destinationId);
                return Result<TripPlan>.Failure(Error.DestinationUnavailable(destinationId));
            }

            destinations.Add(destination);
        }

        if (!IsValidAmount(request.BudgetETB))
        {
            _logger.LogWarning(
                "Trip plan rejected because budget {BudgetETB} is invalid",
                request.BudgetETB);
            return Result<TripPlan>.Failure(
                Error.AmountInvalid("BudgetETB must be positive and have no more than two decimal places."));
        }

        var entryFeeTotal = destinations.Sum(destination => destination.EntryFeeETB ?? 0m);
        if (request.BudgetETB < entryFeeTotal)
        {
            _logger.LogWarning(
                "Trip plan rejected because budget {BudgetETB} is below known entry fees {EntryFeeTotalETB}",
                request.BudgetETB,
                entryFeeTotal);
            return Result<TripPlan>.Failure(
                Error.AmountInvalid("BudgetETB must cover the selected destinations' known entry fees."));
        }

        var tripPlan = new TripPlan
        {
            Id = Interlocked.Increment(ref _nextId),
            OwnerId = ownerId,
            Name = request.Name.Trim(),
            DestinationIds = request.DestinationIds.ToArray(),
            DurationDays = request.DurationDays,
            VisitorContact = request.VisitorContact,
            BudgetETB = request.BudgetETB,
            Status = TripPlanStatus.Planned,
            Notes = request.Notes
        };

        TripPlans[tripPlan.Id] = tripPlan;
        var visitor = _userStore.FindById(ownerId);
        _eventPublisher.PublishAsync(new TripPlanCreated(
            tripPlan.Id,
            ownerId,
            visitor?.Name ?? "Landora Visitor",
            visitor?.Email ?? "visitor@landora.local",
            destinations.Select(destination => destination.Name).ToArray(),
            tripPlan.BudgetETB,
            DateTimeOffset.UtcNow)).GetAwaiter().GetResult();
        _logger.LogInformation(
            "Created trip plan {TripPlanId} with {DestinationCount} destinations",
            tripPlan.Id,
            tripPlan.DestinationIds.Count);
        return Result<TripPlan>.Success(tripPlan);
    }

    public TripPlanDto? GetById(int id)
    {
        if (!TripPlans.TryGetValue(id, out var tripPlan))
        {
            _logger.LogDebug("Trip plan {TripPlanId} was not found", id);
            return null;
        }

        _logger.LogDebug("Retrieved trip plan {TripPlanId}", id);
        return tripPlan.ToDto();
    }

    private static bool IsValidAmount(decimal amount)
    {
        var scale = (decimal.GetBits(amount)[3] >> 16) & 0x7F;
        return amount > 0 && scale <= 2;
    }
}
