using Landora.Api.Models;

namespace Landora.Api.Services;

public interface IDestinationService
{
    IReadOnlyList<DestinationDto> Search(string? region, int page, int limit);
    DestinationDto? GetById(int id);
}
