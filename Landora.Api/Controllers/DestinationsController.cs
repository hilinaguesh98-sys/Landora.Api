using Landora.Api.Models;
using Landora.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Landora.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/destinations")]
public sealed class DestinationsController : ControllerBase
{
    private readonly IDestinationService _destinationService;

    public DestinationsController(IDestinationService destinationService)
    {
        _destinationService = destinationService;
    }

    /// <summary>Search destinations using optional region, category, fee, and pagination filters.</summary>
    /// <param name="query">Filters and pagination values for the destination search.</param>
    /// <response code="200">Returns the matching destinations.</response>
    /// <response code="400">One or more query values are invalid.</response>
    /// <response code="405">The HTTP method is not supported for this route.</response>
    /// <response code="500">An unexpected server error occurred.</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<DestinationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status405MethodNotAllowed)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<IReadOnlyList<DestinationDto>> Search([FromQuery] DestinationQuery query)
    {
        return Ok(_destinationService.Search(query));
    }

    /// <summary>Get one destination by its integer identifier.</summary>
    /// <param name="id">The destination identifier.</param>
    /// <response code="200">Returns the requested destination.</response>
    /// <response code="404">No destination exists with the supplied identifier.</response>
    /// <response code="405">The HTTP method is not supported for this route.</response>
    /// <response code="500">An unexpected server error occurred.</response>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(DestinationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status405MethodNotAllowed)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<DestinationDto> GetOne(int id)
    {
        var destination = _destinationService.GetById(id);
        return destination is null
            ? ToProblem(Error.DestinationNotFound(id))
            : Ok(destination);
    }

    [HttpPost]
    [Authorize(Roles = "TourismEditor,Administrator")]
    public ActionResult<DestinationDto> Create([FromBody] CreateDestinationRequest request)
    {
        var destination = _destinationService.Create(request);
        return CreatedAtAction(nameof(GetOne), new { id = destination.Id }, destination);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "TourismEditor,Administrator")]
    public ActionResult<DestinationDto> Update(int id, [FromBody] UpdateDestinationRequest request)
    {
        var destination = _destinationService.Update(id, request);
        return destination is null
            ? ToProblem(Error.DestinationNotFound(id))
            : Ok(destination);
    }

    private ObjectResult ToProblem(Error error)
    {
        var result = Problem(error.Message, statusCode: error.StatusCode, title: error.Code);
        if (result.Value is ProblemDetails problem)
        {
            problem.Extensions["code"] = error.Code;
        }

        return result;
    }
}
