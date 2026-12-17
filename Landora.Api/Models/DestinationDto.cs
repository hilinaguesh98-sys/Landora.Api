namespace Landora.Api.Models;

public sealed record DestinationDto(
    int Id,
    string Name,
    string Region,
    string Category,
    string Description,
    decimal? EntryFeeETB,
    bool IsAvailable);
