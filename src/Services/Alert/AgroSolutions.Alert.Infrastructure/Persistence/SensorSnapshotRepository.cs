using AgroSolutions.Alert.Domain.Entities;
using AgroSolutions.Alert.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions.Alert.Infrastructure.Persistence;

public class SensorSnapshotRepository : ISensorSnapshotRepository
{
    private readonly AlertDbContext _context;

    public SensorSnapshotRepository(AlertDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(SensorSnapshot snapshot, CancellationToken ct = default)
        => await _context.SensorSnapshots.AddAsync(snapshot, ct);

    public async Task<IReadOnlyList<SensorSnapshot>> GetByPlotIdInPeriodAsync(
        Guid plotId, DateTime from, DateTime to, CancellationToken ct = default)
        => await _context.SensorSnapshots
            .Where(s => s.PlotId == plotId && s.ReadingTimestamp >= from && s.ReadingTimestamp <= to)
            .OrderBy(s => s.ReadingTimestamp)
            .ToListAsync(ct);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}
