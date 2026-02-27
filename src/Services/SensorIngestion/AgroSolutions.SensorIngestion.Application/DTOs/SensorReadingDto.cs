namespace AgroSolutions.SensorIngestion.Application.DTOs;

public record SensorReadingDto(
    Guid Id,
    Guid PlotId,
    double SoilMoisture,
    double Temperature,
    double Precipitation,
    DateTime ReadingTimestamp,
    DateTime CreatedAt
);

public record SensorReadingSummaryDto(
    Guid PlotId,
    double AvgSoilMoisture,
    double AvgTemperature,
    double TotalPrecipitation,
    int ReadingCount,
    DateTime? LastReadingAt
);
