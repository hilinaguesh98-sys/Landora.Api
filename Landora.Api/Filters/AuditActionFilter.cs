using System.Collections;
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Landora.Api.Filters;

public sealed class AuditActionFilter : IAsyncActionFilter
{
    private static readonly string[] SensitiveNameParts =
    [
        "apikey",
        "authorization",
        "contact",
        "mobile",
        "password",
        "phone",
        "secret",
        "token"
    ];

    private readonly ILogger<AuditActionFilter> _logger;

    public AuditActionFilter(ILogger<AuditActionFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var actionName = context.ActionDescriptor is ControllerActionDescriptor descriptor
            ? $"{descriptor.ControllerName}.{descriptor.ActionName}"
            : context.ActionDescriptor.DisplayName;

        var safeArguments = context.ActionArguments.ToDictionary(
            argument => argument.Key,
            argument => RedactSensitiveValues(argument.Value));

        _logger.LogInformation(
            "Audit action {ActionName} with bound arguments {BoundArguments}",
            actionName,
            JsonSerializer.Serialize(safeArguments));

        await next();
    }

    private static object? RedactSensitiveValues(object? value)
    {
        if (value is null || IsSimple(value.GetType()))
        {
            return value;
        }

        if (value is CancellationToken)
        {
            return "[CancellationToken]";
        }

        if (value is IFormFile file)
        {
            return $"[File: {file.Length} bytes]";
        }

        if (value is IDictionary dictionary)
        {
            var entries = new Dictionary<string, object?>();
            foreach (DictionaryEntry entry in dictionary)
            {
                var name = entry.Key?.ToString() ?? string.Empty;
                entries[name] = IsSensitive(name)
                    ? "[REDACTED]"
                    : RedactSensitiveValues(entry.Value);
            }

            return entries;
        }

        if (value is IEnumerable sequence)
        {
            return sequence.Cast<object?>()
                .Select(RedactSensitiveValues)
                .ToArray();
        }

        var properties = value.GetType()
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.CanRead && property.GetIndexParameters().Length == 0);

        return properties.ToDictionary(
            property => property.Name,
            property => IsSensitive(property.Name)
                ? "[REDACTED]"
                : RedactSensitiveValues(property.GetValue(value)));
    }

    private static bool IsSensitive(string name) =>
        SensitiveNameParts.Any(part => name.Contains(part, StringComparison.OrdinalIgnoreCase));

    private static bool IsSimple(Type type) =>
        type.IsPrimitive
        || type.IsEnum
        || type == typeof(string)
        || type == typeof(decimal)
        || type == typeof(DateTime)
        || type == typeof(DateTimeOffset)
        || type == typeof(Guid)
        || type == typeof(TimeSpan);
}
