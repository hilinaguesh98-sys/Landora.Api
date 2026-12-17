namespace Landora.Api.Models;

public sealed record DestinationDto(
    int Id,
    string Name,
    string Region,
    string Description,
    decimal? EntryFeeETB);
