using Landora.Api.Mappings;
using Landora.Api.Models;
using Landora.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Landora.Api.Controllers;

[ApiController]
[Route("api/v1/trip-plans")]
public sealed class TripPlansController : ControllerBase
{
    private readonly ITripPlanService _tripPlanService;

    public TripPlansController(ITripPlanService tripPlanService)
    {
        _tripPlanService = tripPlanService;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TripPlanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status405MethodNotAllowed)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<TripPlanDto> GetOne(int id)
    {
        var tripPlan = _tripPlanService.GetById(id);
        return tripPlan is null
            ? ToProblem(Error.TripPlanNotFound(id))
            : Ok(tripPlan);
    }

    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(TripPlanDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status405MethodNotAllowed)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<TripPlanDto> Create(CreateTripPlanRequest request)
    {
        var result = _tripPlanService.Create(request);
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
