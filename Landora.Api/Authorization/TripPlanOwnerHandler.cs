using System.Security.Claims;
using Landora.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace Landora.Api.Authorization;

public sealed class TripPlanOwnerHandler : AuthorizationHandler<TripPlanOwnerRequirement, TripPlanDto>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        TripPlanOwnerRequirement requirement,
        TripPlanDto resource)
    {
        if (context.User.IsInRole("TourismEditor")
            || context.User.IsInRole("Administrator"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var subject = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? context.User.FindFirstValue("sub");
        if (Guid.TryParse(subject, out var subjectId)
            && subjectId == resource.OwnerId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
