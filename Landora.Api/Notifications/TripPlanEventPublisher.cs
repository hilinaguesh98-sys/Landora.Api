namespace Landora.Api.Notifications;

public sealed class TripPlanEventPublisher : ITripPlanEventPublisher
{
    private readonly IEnumerable<ITripPlanCreatedHandler> _handlers;

    public TripPlanEventPublisher(IEnumerable<ITripPlanCreatedHandler> handlers)
    {
        _handlers = handlers;
    }

    public async Task PublishAsync(
        TripPlanCreated notification,
        CancellationToken cancellationToken = default)
    {
        foreach (var handler in _handlers)
        {
            await handler.HandleAsync(notification, cancellationToken);
        }
    }
}
