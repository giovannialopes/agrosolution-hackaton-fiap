using AgroSolutions.Alert.Application.Services;
using AgroSolutions.MessageBus;
using AgroSolutions.MessageBus.Events;
using Microsoft.Extensions.Logging;

namespace AgroSolutions.Alert.Application.Consumers;

public class SensorDataConsumer : IEventConsumer<SensorDataReceivedEvent>
{
    private readonly AlertProcessor _alertProcessor;
    private readonly ILogger<SensorDataConsumer> _logger;

    public SensorDataConsumer(AlertProcessor alertProcessor, ILogger<SensorDataConsumer> logger)
    {
        _alertProcessor = alertProcessor;
        _logger = logger;
    }

    public async Task HandleAsync(SensorDataReceivedEvent @event, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "Processing sensor event for PlotId {PlotId}: Moisture={Moisture}%, Temp={Temp}°C, Precip={Precip}mm",
            @event.PlotId, @event.SoilMoisture, @event.Temperature, @event.Precipitation);

        await _alertProcessor.ProcessSensorDataAsync(
            @event.PlotId,
            @event.SoilMoisture,
            @event.Temperature,
            @event.Precipitation,
            @event.ReadingTimestamp,
            ct);
    }
}
