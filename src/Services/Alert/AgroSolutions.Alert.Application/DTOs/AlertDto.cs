namespace AgroSolutions.Alert.Application.DTOs;

public record AlertDto(
    Guid Id,
    Guid PlotId,
    string Type,
    string Severity,
    string Status,
    string Description,
    DateTime CreatedAt,
    DateTime? ResolvedAt
);

public record PlotStatusDto(
    Guid PlotId,
    string Status,
    int ActiveAlertCount,
    List<AlertDto> ActiveAlerts
);
