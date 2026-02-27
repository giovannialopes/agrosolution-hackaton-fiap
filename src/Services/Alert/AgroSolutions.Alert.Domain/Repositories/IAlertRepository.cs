using AgroSolutions.Alert.Domain.Enums;
using AgroSolutions.Common.Domain;
using AlertEntity = AgroSolutions.Alert.Domain.Entities.Alert;

namespace AgroSolutions.Alert.Domain.Repositories;

public interface IAlertRepository : IRepository<AlertEntity>
{
    Task<IReadOnlyList<AlertEntity>> GetActiveAlertsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<AlertEntity>> GetByPlotIdAsync(Guid plotId, CancellationToken ct = default);
    Task<AlertEntity?> GetActiveAlertByPlotAndTypeAsync(Guid plotId, AlertType type, CancellationToken ct = default);
    Task<IReadOnlyList<AlertEntity>> GetAlertsByStatusAsync(AlertStatus status, CancellationToken ct = default);
}
