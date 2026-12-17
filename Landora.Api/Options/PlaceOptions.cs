namespace Landora.Api.Options;

public sealed class PlaceOptions
{
    public const string SectionName = "PlaceOptions";

    public int DefaultPageSize { get; set; }
    public double MaximumDistanceKm { get; set; }
}
