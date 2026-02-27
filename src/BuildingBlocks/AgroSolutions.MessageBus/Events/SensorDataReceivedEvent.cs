namespace AgroSolutions.MessageBus.Events;

public record SensorDataReceivedEvent : IntegrationEvent
{
    public Guid PlotId { get; init; }
    public double SoilMoisture { get; init; }
    public double Temperature { get; init; }
    public double Precipitation { get; init; }
    public DateTime ReadingTimestamp { get; init; }
}
