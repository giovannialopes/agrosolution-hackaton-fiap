using AgroSolutions.SensorIngestion.Application.DTOs;
using AgroSolutions.SensorIngestion.Domain.Entities;

namespace AgroSolutions.SensorIngestion.Application.Mappings;

public static class SensorMapper
{
    public static SensorReadingDto ToDto(this SensorReading reading) => new(
        reading.Id,
        reading.PlotId,
        reading.SoilMoisture,
        reading.Temperature,
        reading.Precipitation,
        reading.ReadingTimestamp,
        reading.CreatedAt
    );
}
