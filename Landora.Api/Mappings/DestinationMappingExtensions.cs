using Landora.Api.Models;

namespace Landora.Api.Mappings;

public static class DestinationMappingExtensions
{
    public static DestinationDto ToDto(this Destination destination) =>
        new(
            destination.Id,
            destination.Name,
            destination.Region,
            destination.Category,
            destination.Description,
            destination.EntryFeeETB,
            destination.IsAvailable);
}
