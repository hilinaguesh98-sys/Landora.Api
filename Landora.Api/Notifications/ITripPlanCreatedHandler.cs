namespace Landora.Api.Notifications;

public interface ITripPlanCreatedHandler
{
    Task HandleAsync(TripPlanCreated notification, CancellationToken cancellationToken = default);
}
