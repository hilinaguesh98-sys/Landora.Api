using System.ComponentModel.DataAnnotations;
using Landora.Api.Validation;

namespace Landora.Api.Models;

/// <summary>Information needed to create a trip plan.</summary>
/// <example>
/// {
///   "name": "Historic North",
///   "destinationIds": [2],
///   "durationDays": 4,
///   "visitorContact": "0912345678",
///   "budgetETB": 500,
///   "notes": null
/// }
/// </example>
public sealed record CreateTripPlanRequest(
    [param: Required(ErrorMessage = "A trip plan name is required.")]
    [param: StringLength(100, MinimumLength = 3, ErrorMessage = "The name must be between 3 and 100 characters.")]
    string Name,
    [param: Required(ErrorMessage = "At least one destination is required.")]
    [param: MinLength(1, ErrorMessage = "Select at least one destination.")]
    IReadOnlyList<int> DestinationIds,
    [param: Range(1, 30, ErrorMessage = "DurationDays must be between 1 and 30.")]
    int DurationDays,
    [param: Required(ErrorMessage = "A visitor contact number is required.")]
    [param: EthiopianMobile]
    string VisitorContact,
    [param: Required(ErrorMessage = "A trip budget in ETB is required.")]
    [param: EtbAmount]
    decimal BudgetETB,
    string? Notes);
