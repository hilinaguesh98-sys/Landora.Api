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
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TripPlanDto> GetOne(int id)
    {
        var tripPlan = _tripPlanService.GetById(id);
        return tripPlan is null ? NotFound() : Ok(tripPlan);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TripPlanDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<TripPlanDto> Create(CreateTripPlanRequest request)
    {
        var tripPlan = _tripPlanService.Create(request);
        return CreatedAtAction(nameof(GetOne), new { id = tripPlan.Id }, tripPlan);
    }
}
