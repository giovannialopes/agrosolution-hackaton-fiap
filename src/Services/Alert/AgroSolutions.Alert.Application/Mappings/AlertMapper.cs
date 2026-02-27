using AgroSolutions.Alert.Application.DTOs;
using AlertEntity = AgroSolutions.Alert.Domain.Entities.Alert;

namespace AgroSolutions.Alert.Application.Mappings;

public static class AlertMapper
{
    public static AlertDto ToDto(this AlertEntity alert) => new(
        alert.Id,
        alert.PlotId,
        alert.Type.ToString(),
        alert.Severity.ToString(),
        alert.Status.ToString(),
        alert.Description,
        alert.CreatedAt,
        alert.ResolvedAt
    );
}
