using AgroSolutions.MessageBus;
using AgroSolutions.MessageBus.Events;
using AgroSolutions.SensorIngestion.Application.DTOs;
using AgroSolutions.SensorIngestion.Application.Mappings;
using AgroSolutions.SensorIngestion.Domain.Entities;
using AgroSolutions.SensorIngestion.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AgroSolutions.SensorIngestion.Application.Commands.IngestBatch;

public class IngestBatchHandler : IRequestHandler<IngestBatchCommand, List<SensorReadingDto>>
{
    private readonly ISensorReadingRepository _repository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<IngestBatchHandler> _logger;

    public IngestBatchHandler(
        ISensorReadingRepository repository,
        IEventPublisher eventPublisher,
        ILogger<IngestBatchHandler> logger)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task<List<SensorReadingDto>> Handle(IngestBatchCommand request, CancellationToken cancellationToken)
    {
        var results = new List<SensorReadingDto>();

        foreach (var item in request.Readings)
        {
            var reading = SensorReading.Create(
                item.PlotId,
                item.SoilMoisture,
                item.Temperature,
                item.Precipitation,
                item.ReadingTimestamp);

            await _repository.AddAsync(reading, cancellationToken);
            results.Add(reading.ToDto());
        }

        await _repository.SaveChangesAsync(cancellationToken);

        foreach (var dto in results)
        {
            try
            {
                var @event = new SensorDataReceivedEvent
                {
                    PlotId = dto.PlotId,
                    SoilMoisture = dto.SoilMoisture,
                    Temperature = dto.Temperature,
                    Precipitation = dto.Precipitation,
                    ReadingTimestamp = dto.ReadingTimestamp
                };
                await _eventPublisher.PublishAsync(@event, "sensor.data.received", cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish batch event for PlotId {PlotId}", dto.PlotId);
            }
        }

        _logger.LogInformation("Batch ingested: {Count} readings", results.Count);
        return results;
    }
}
