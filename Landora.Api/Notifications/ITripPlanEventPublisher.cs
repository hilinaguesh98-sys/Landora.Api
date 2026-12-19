namespace Landora.Api.Notifications;

public interface ITripPlanEventPublisher
{
    Task PublishAsync(TripPlanCreated notification, CancellationToken cancellationToken = default);
}
