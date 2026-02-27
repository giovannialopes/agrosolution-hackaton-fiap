namespace AgroSolutions.MessageBus.Events;

public record AlertGeneratedEvent : IntegrationEvent
{
    public Guid AlertId { get; init; }
    public Guid PlotId { get; init; }
    public string AlertType { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Severity { get; init; } = string.Empty;
}
