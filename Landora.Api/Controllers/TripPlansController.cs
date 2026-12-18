using Landora.Api.Mappings;
using Landora.Api.Authorization;
using Landora.Api.Models;
using Landora.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Landora.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/trip-plans")]
public sealed class TripPlansController : ControllerBase
{
    private readonly ITripPlanService _tripPlanService;
    private readonly IAuthorizationService _authorizationService;

    public TripPlansController(
        ITripPlanService tripPlanService,
        IAuthorizationService authorizationService)
    {
        _tripPlanService = tripPlanService;
        _authorizationService = authorizationService;
    }

    /// <summary>Get one trip plan by its integer identifier.</summary>
    /// <param name="id">The trip-plan identifier.</param>
    /// <response code="200">Returns the requested trip plan.</response>
    /// <response code="401">An access token is required or invalid.</response>
    /// <response code="404">No trip plan exists with the supplied identifier.</response>
    /// <response code="405">The HTTP method is not supported for this route.</response>
    /// <response code="500">An unexpected server error occurred.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TripPlanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status405MethodNotAllowed)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TripPlanDto>> GetOne(int id)
    {
        var tripPlan = _tripPlanService.GetById(id);
        if (tripPlan is null)
        {
            return ToProblem(Error.TripPlanNotFound(id));
        }

        var authorization = await _authorizationService.AuthorizeAsync(
            User,
            tripPlan,
            new TripPlanOwnerRequirement());
        return authorization.Succeeded
            ? Ok(tripPlan)
            : StatusCode(StatusCodes.Status403Forbidden);
    }

    /// <summary>Create a trip plan for the selected available destinations.</summary>
    /// <param name="request">The trip-plan details, including visitor contact and ETB budget.</param>
    /// <response code="201">Creates the trip plan and returns its location.</response>
    /// <response code="400">The request is invalid or the budget cannot cover known entry fees.</response>
    /// <response code="404">A selected destination does not exist.</response>
    /// <response code="401">An access token is required or invalid.</response>
    /// <response code="405">The HTTP method is not supported for this route.</response>
    /// <response code="409">A selected destination is unavailable for trip planning.</response>
    /// <response code="415">The request body must use application/json.</response>
    /// <response code="500">An unexpected server error occurred.</response>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(TripPlanDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status405MethodNotAllowed)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public ActionResult<TripPlanDto> Create(CreateTripPlanRequest request)
    {
        var subject = User.FindFirst("sub")?.Value;
        if (!Guid.TryParse(subject, out var ownerId))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        var result = _tripPlanService.Create(request, ownerId);
        if (result.Error is { } error)
        {
            return ToProblem(error);
        }

        var tripPlan = result.Value
            ?? throw new InvalidOperationException("A successful trip plan result must contain a value.");

        return CreatedAtAction(nameof(GetOne), new { id = tripPlan.Id }, tripPlan.ToDto());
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
