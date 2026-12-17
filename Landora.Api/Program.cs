using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Landora.Api.Documentation;
using Landora.Api.Filters;
using Landora.Api.Middleware;
using Landora.Api.Services;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
    })
    .AddMvcOptions(options => options.Filters.AddService<AuditActionFilter>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Landora API",
        Version = "v1"
    });
    options.AddServer(new OpenApiServer { Url = "http://localhost:5120" });
    options.IncludeXmlComments(Path.Combine(
        AppContext.BaseDirectory,
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));
    options.OperationFilter<CreateTripPlanExampleOperationFilter>();
});
builder.Services.AddScoped<AuditActionFilter>();
builder.Services.AddScoped<IDestinationService, DestinationService>();
builder.Services.AddScoped<ITripPlanService, TripPlanService>();

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Map("/admin", admin =>
{
    admin.UseMiddleware<ApiKeyMiddleware>();
    admin.Run(async context =>
    {
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync("Admin branch reached.");
    });
});

app.UseAuthorization();
app.MapControllers();

app.Run();
