namespace Landora.Api.Models;

public sealed class Place
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string Category { get; init; }
    public required string Location { get; init; }
    public required string Description { get; init; }
    public double DistanceFromAddisAbabaKm { get; init; }
}
