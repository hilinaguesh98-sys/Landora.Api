using System.ComponentModel.DataAnnotations;

namespace Landora.Api.Models;

public sealed record CreateTripPlanRequest(
    [param: Required, StringLength(100, MinimumLength = 1)] string Name,
    [param: Required, MinLength(1)] IReadOnlyList<int> DestinationIds,
    string? Notes);
