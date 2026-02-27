using AgroSolutions.Alert.Domain.Entities;

namespace AgroSolutions.Alert.Domain.Repositories;

public interface ISensorSnapshotRepository
{
    Task AddAsync(SensorSnapshot snapshot, CancellationToken ct = default);
    Task<IReadOnlyList<SensorSnapshot>> GetByPlotIdInPeriodAsync(
        Guid plotId, DateTime from, DateTime to, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
