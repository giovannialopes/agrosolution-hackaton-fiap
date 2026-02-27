using AgroSolutions.MessageBus;
using AgroSolutions.MessageBus.Events;
using AgroSolutions.SensorIngestion.Application.DTOs;
using AgroSolutions.SensorIngestion.Application.Mappings;
using AgroSolutions.SensorIngestion.Domain.Entities;
using AgroSolutions.SensorIngestion.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgroSolutions.SensorIngestion.Application.Commands.IngestSensorData;

public class IngestSensorDataHandler : IRequestHandler<IngestSensorDataCommand, SensorReadingDto>
{
    private readonly ISensorReadingRepository _repository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<IngestSensorDataHandler> _logger;

    public IngestSensorDataHandler(
        ISensorReadingRepository repository,
        IEventPublisher eventPublisher,
        ILogger<IngestSensorDataHandler> logger)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task<SensorReadingDto> Handle(IngestSensorDataCommand request, CancellationToken cancellationToken)
    {
        var reading = SensorReading.Create(
            request.PlotId,
            request.SoilMoisture,
            request.Temperature,
            request.Precipitation,
            request.ReadingTimestamp);

        await _repository.AddAsync(reading, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        var @event = new SensorDataReceivedEvent
        {
            PlotId = reading.PlotId,
            SoilMoisture = reading.SoilMoisture,
            Temperature = reading.Temperature,
            Precipitation = reading.Precipitation,
            ReadingTimestamp = reading.ReadingTimestamp
        };

        try
        {
            await _eventPublisher.PublishAsync(@event, "sensor.data.received", cancellationToken);
            _logger.LogInformation(
                "Sensor data published for PlotId {PlotId}: Moisture={Moisture}%, Temp={Temp}°C, Precip={Precip}mm",
                reading.PlotId, reading.SoilMoisture, reading.Temperature, reading.Precipitation);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to publish sensor event for PlotId {PlotId}. Data persisted locally, will retry.",
                reading.PlotId);
        }

        return reading.ToDto();
    }
}
