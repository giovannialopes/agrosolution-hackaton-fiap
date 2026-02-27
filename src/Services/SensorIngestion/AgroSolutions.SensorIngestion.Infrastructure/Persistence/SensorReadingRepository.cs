using System.Linq.Expressions;
using AgroSolutions.SensorIngestion.Domain.Entities;
using AgroSolutions.SensorIngestion.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions.SensorIngestion.Infrastructure.Persistence;

public class SensorReadingRepository : ISensorReadingRepository
{
    private readonly SensorDbContext _context;

    public SensorReadingRepository(SensorDbContext context)
    {
        _context = context;
    }

    public async Task<SensorReading?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.SensorReadings.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<SensorReading>> GetAllAsync(CancellationToken ct = default)
        => await _context.SensorReadings.OrderByDescending(r => r.ReadingTimestamp).Take(1000).ToListAsync(ct);

    public async Task<IReadOnlyList<SensorReading>> FindAsync(Expression<Func<SensorReading, bool>> predicate, CancellationToken ct = default)
        => await _context.SensorReadings.Where(predicate).ToListAsync(ct);

    public async Task AddAsync(SensorReading entity, CancellationToken ct = default)
        => await _context.SensorReadings.AddAsync(entity, ct);

    public void Update(SensorReading entity)
        => _context.SensorReadings.Update(entity);

    public void Delete(SensorReading entity)
        => _context.SensorReadings.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public async Task<IReadOnlyList<SensorReading>> GetByPlotIdAsync(
        Guid plotId, DateTime? from = null, DateTime? to = null, int limit = 100, CancellationToken ct = default)
    {
        var query = _context.SensorReadings
            .Where(r => r.PlotId == plotId);

        if (from.HasValue)
            query = query.Where(r => r.ReadingTimestamp >= from.Value);

        if (to.HasValue)
            query = query.Where(r => r.ReadingTimestamp <= to.Value);

        return await query
            .OrderByDescending(r => r.ReadingTimestamp)
            .Take(limit)
            .ToListAsync(ct);
    }

    public async Task<SensorReading?> GetLatestByPlotIdAsync(Guid plotId, CancellationToken ct = default)
        => await _context.SensorReadings
            .Where(r => r.PlotId == plotId)
            .OrderByDescending(r => r.ReadingTimestamp)
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<SensorReading>> GetByPlotIdInPeriodAsync(
        Guid plotId, DateTime from, DateTime to, CancellationToken ct = default)
        => await _context.SensorReadings
            .Where(r => r.PlotId == plotId && r.ReadingTimestamp >= from && r.ReadingTimestamp <= to)
            .OrderBy(r => r.ReadingTimestamp)
            .ToListAsync(ct);
}
