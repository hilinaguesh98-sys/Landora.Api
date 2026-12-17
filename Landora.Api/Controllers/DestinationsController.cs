using Landora.Api.Models;
using Landora.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Landora.Api.Controllers;

[ApiController]
[Route("api/v1/destinations")]
public sealed class DestinationsController : ControllerBase
{
    private readonly IDestinationService _destinationService;

    public DestinationsController(IDestinationService destinationService)
    {
        _destinationService = destinationService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DestinationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status405MethodNotAllowed)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<IReadOnlyList<DestinationDto>> Search([FromQuery] DestinationQuery query)
    {
        return Ok(_destinationService.Search(query));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DestinationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status405MethodNotAllowed)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<DestinationDto> GetOne(int id)
    {
        var destination = _destinationService.GetById(id);
        return destination is null ? NotFound() : Ok(destination);
    }
}
