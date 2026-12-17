using Landora.Api.Models;

namespace Landora.Api.Services;

public interface IPlaceService
{
    IReadOnlyList<Place> GetPlaces(string? category);
    Place? GetPlaceById(int id);
}
