using System.ComponentModel.DataAnnotations;

namespace Landora.Api.Models;

public sealed class DestinationQuery
{
    public string? Region { get; set; }
    public List<string> Regions { get; set; } = [];
    public string? Category { get; set; }

    [Range(typeof(decimal), "0", "10000000")]
    public decimal? MaxEntryFeeEtb { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, int.MaxValue)]
    public int Limit { get; set; } = 10;
}
