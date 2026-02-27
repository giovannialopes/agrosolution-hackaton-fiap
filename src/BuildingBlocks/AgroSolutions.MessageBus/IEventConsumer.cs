namespace AgroSolutions.MessageBus;

public interface IEventConsumer<T> where T : IntegrationEvent
{
    Task HandleAsync(T @event, CancellationToken ct = default);
}
