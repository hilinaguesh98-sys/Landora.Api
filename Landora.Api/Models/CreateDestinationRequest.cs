using System.ComponentModel.DataAnnotations;

namespace Landora.Api.Models;

/// <summary>Information needed to create a destination.</summary>
public sealed record CreateDestinationRequest(
    [param: Required, StringLength(100, MinimumLength = 3)] string Name,
    [param: Required, StringLength(100)] string Region,
    [param: Required, StringLength(100)] string Category,
    [param: Required, StringLength(1000)] string Description,
    decimal? EntryFeeETB,
    bool IsAvailable = true);
