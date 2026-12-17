using System.ComponentModel.DataAnnotations;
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
    public ActionResult<IReadOnlyList<DestinationDto>> Search(
        [FromQuery] string? region,
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, int.MaxValue)] int limit = 10)
    {
        return Ok(_destinationService.Search(region, page, limit));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DestinationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<DestinationDto> GetById(int id)
    {
        var destination = _destinationService.GetById(id);
        return destination is null ? NotFound() : Ok(destination);
    }
}
