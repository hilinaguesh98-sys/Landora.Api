using Landora.Api.Models;

namespace Landora.Api.Services;

public interface IDestinationService
{
    IReadOnlyList<DestinationDto> Search(DestinationQuery query);
    DestinationDto? GetById(int id);
    DestinationDto Create(CreateDestinationRequest request);
    DestinationDto? Update(int id, UpdateDestinationRequest request);
}
