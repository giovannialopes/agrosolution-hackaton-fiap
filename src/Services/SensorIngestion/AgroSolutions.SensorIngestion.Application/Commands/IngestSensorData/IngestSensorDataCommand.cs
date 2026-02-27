using AgroSolutions.SensorIngestion.Application.DTOs;
using MediatR;

namespace AgroSolutions.SensorIngestion.Application.Commands.IngestSensorData;

public record IngestSensorDataCommand(
    Guid PlotId,
    double SoilMoisture,
    double Temperature,
    double Precipitation,
    DateTime? ReadingTimestamp = null
) : IRequest<SensorReadingDto>;
