using Landora.Api.Models;
using Landora.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Landora.Api.Controllers;

[ApiController]
[Route("api/v1/places")]
public sealed class PlacesController : ControllerBase
{
    private readonly IPlaceService _placeService;

    public PlacesController(IPlaceService placeService)
    {
        _placeService = placeService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Place>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Place>> GetPlaces([FromQuery] string? category)
    {
        return Ok(_placeService.GetPlaces(category));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Place), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Place> GetPlaceById(int id)
    {
        var place = _placeService.GetPlaceById(id);
        return place is null ? NotFound() : Ok(place);
    }
}
