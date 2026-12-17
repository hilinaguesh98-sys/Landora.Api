using System.Text.Json.Nodes;
using Landora.Api.Controllers;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Landora.Api.Documentation;

public sealed class CreateTripPlanExampleOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.MethodInfo.DeclaringType != typeof(TripPlansController)
            || context.MethodInfo.Name != nameof(TripPlansController.Create)
            || operation.RequestBody is null
            || operation.RequestBody.Content is null
            || !operation.RequestBody.Content.TryGetValue("application/json", out var existingMediaType)
            || existingMediaType is not OpenApiMediaType concreteMediaType)
        {
            return;
        }

        var mediaType = new OpenApiMediaType(concreteMediaType)
        {
            Example = JsonNode.Parse(
                """
                {
                  "name": "Historic North",
                  "destinationIds": [2],
                  "durationDays": 4,
                  "visitorContact": "0912345678",
                  "budgetETB": 500,
                  "notes": null
                }
                """)
        };
        operation.RequestBody.Content["application/json"] = mediaType;
    }
}
