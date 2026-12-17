using Landora.Api.Validation;

namespace Landora.Api.Models;

public sealed class Destination
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string Region { get; init; }
    public required string Category { get; init; }
    public required string Description { get; init; }

    [EtbAmount]
    public decimal? EntryFeeETB { get; init; }
    public bool IsAvailable { get; init; } = true;
}
