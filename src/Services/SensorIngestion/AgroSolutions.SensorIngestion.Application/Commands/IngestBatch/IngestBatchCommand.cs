using AgroSolutions.SensorIngestion.Application.DTOs;
using MediatR;

namespace AgroSolutions.SensorIngestion.Application.Commands.IngestBatch;

public record IngestBatchCommand(List<IngestBatchItem> Readings) : IRequest<List<SensorReadingDto>>;

public record IngestBatchItem(
    Guid PlotId,
    double SoilMoisture,
    double Temperature,
    double Precipitation,
    DateTime? ReadingTimestamp = null
);
