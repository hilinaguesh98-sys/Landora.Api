using System.Globalization;
using System.Net;
using Landora.Api.Services;

namespace Landora.Api.Notifications;

public sealed class TripPlanCreatedEmailHandler : ITripPlanCreatedHandler
{
    private readonly IEmailSender _emailSender;
    private readonly IWebHostEnvironment _environment;

    public TripPlanCreatedEmailHandler(
        IEmailSender emailSender,
        IWebHostEnvironment environment)
    {
        _emailSender = emailSender;
        _environment = environment;
    }

    public async Task HandleAsync(
        TripPlanCreated notification,
        CancellationToken cancellationToken = default)
    {
        var addisTime = ToAddisTime(notification.CreatedAt);
        var tripDate = addisTime.ToString(
            "dd MMMM yyyy 'at' HH:mm",
            CultureInfo.InvariantCulture);
        var destinationNames = string.Join(", ", notification.DestinationNames);
        var reference = $"TRIP-{notification.TripPlanId:D6}";
        var budget = $"ETB {notification.BudgetETB.ToString("N2", CultureInfo.InvariantCulture)}";

        var textTemplate = await File.ReadAllTextAsync(
            Path.Combine(_environment.ContentRootPath, "Templates", "trip-plan-confirmed.txt"),
            cancellationToken);
        var htmlTemplate = await File.ReadAllTextAsync(
            Path.Combine(_environment.ContentRootPath, "Templates", "trip-plan-confirmed.html"),
            cancellationToken);

        var textValues = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Visitor"] = notification.VisitorName,
            ["Destination"] = destinationNames,
            ["Reference"] = reference,
            ["TripDate"] = tripDate,
            ["Budget"] = budget
        };
        var htmlValues = textValues.ToDictionary(
            pair => pair.Key,
            pair => WebUtility.HtmlEncode(pair.Value),
            StringComparer.Ordinal);

        var message = new EmailMessage(
            notification.VisitorEmail,
            $"Trip plan confirmed - {reference}",
            TemplateRenderer.Render(htmlTemplate, htmlValues),
            TemplateRenderer.Render(textTemplate, textValues));

        await _emailSender.SendAsync(message, cancellationToken);
    }

    private static DateTimeOffset ToAddisTime(DateTimeOffset utc)
    {
        var addisZone = FindAddisAbabaTimeZone();
        return TimeZoneInfo.ConvertTime(utc, addisZone);
    }

    private static TimeZoneInfo FindAddisAbabaTimeZone()
    {
        foreach (var id in new[] { "Ethiopia Standard Time", "Africa/Addis_Ababa", "Africa/Nairobi" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        return TimeZoneInfo.CreateCustomTimeZone(
            "Addis Ababa",
            TimeSpan.FromHours(3),
            "Addis Ababa",
            "Addis Ababa");
    }
}
