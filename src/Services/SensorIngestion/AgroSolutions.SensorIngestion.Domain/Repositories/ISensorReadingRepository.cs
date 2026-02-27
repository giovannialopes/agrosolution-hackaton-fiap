using AgroSolutions.Common.Domain;
using AgroSolutions.SensorIngestion.Domain.Entities;

namespace AgroSolutions.SensorIngestion.Domain.Repositories;

public interface ISensorReadingRepository : IRepository<SensorReading>
{
    Task<IReadOnlyList<SensorReading>> GetByPlotIdAsync(
        Guid plotId,
        DateTime? from = null,
        DateTime? to = null,
        int limit = 100,
        CancellationToken ct = default);

    Task<SensorReading?> GetLatestByPlotIdAsync(Guid plotId, CancellationToken ct = default);

    Task<IReadOnlyList<SensorReading>> GetByPlotIdInPeriodAsync(
        Guid plotId,
        DateTime from,
        DateTime to,
        CancellationToken ct = default);
}
