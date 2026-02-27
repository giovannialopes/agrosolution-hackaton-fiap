namespace AgroSolutions.Property.Application.DTOs;

public record PropertyDto(
    Guid Id,
    string Name,
    string Location,
    double TotalAreaHectares,
    Guid OwnerId,
    bool IsActive,
    DateTime CreatedAt,
    List<PlotDto> Plots
);

public record PlotDto(
    Guid Id,
    Guid PropertyId,
    string Name,
    string CropType,
    double AreaHectares,
    bool IsActive,
    DateTime CreatedAt
);

public record PropertySummaryDto(
    Guid Id,
    string Name,
    string Location,
    double TotalAreaHectares,
    int PlotCount,
    DateTime CreatedAt
);
