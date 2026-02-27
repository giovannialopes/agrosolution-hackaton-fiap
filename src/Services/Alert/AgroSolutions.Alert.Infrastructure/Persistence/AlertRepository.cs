using System.Linq.Expressions;
using AgroSolutions.Alert.Domain.Enums;
using AgroSolutions.Alert.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using AlertEntity = AgroSolutions.Alert.Domain.Entities.Alert;

namespace AgroSolutions.Alert.Infrastructure.Persistence;

public class AlertRepository : IAlertRepository
{
    private readonly AlertDbContext _context;

    public AlertRepository(AlertDbContext context)
    {
        _context = context;
    }

    public async Task<AlertEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Alerts.FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<AlertEntity>> GetAllAsync(CancellationToken ct = default)
        => await _context.Alerts.OrderByDescending(a => a.CreatedAt).ToListAsync(ct);

    public async Task<IReadOnlyList<AlertEntity>> FindAsync(Expression<Func<AlertEntity, bool>> predicate, CancellationToken ct = default)
        => await _context.Alerts.Where(predicate).ToListAsync(ct);

    public async Task AddAsync(AlertEntity entity, CancellationToken ct = default)
        => await _context.Alerts.AddAsync(entity, ct);

    public void Update(AlertEntity entity)
        => _context.Alerts.Update(entity);

    public void Delete(AlertEntity entity)
        => _context.Alerts.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public async Task<IReadOnlyList<AlertEntity>> GetActiveAlertsAsync(CancellationToken ct = default)
        => await _context.Alerts
            .Where(a => a.Status == AlertStatus.Active || a.Status == AlertStatus.Acknowledged)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<AlertEntity>> GetByPlotIdAsync(Guid plotId, CancellationToken ct = default)
        => await _context.Alerts
            .Where(a => a.PlotId == plotId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

    public async Task<AlertEntity?> GetActiveAlertByPlotAndTypeAsync(Guid plotId, AlertType type, CancellationToken ct = default)
        => await _context.Alerts
            .FirstOrDefaultAsync(a =>
                a.PlotId == plotId &&
                a.Type == type &&
                (a.Status == AlertStatus.Active || a.Status == AlertStatus.Acknowledged), ct);

    public async Task<IReadOnlyList<AlertEntity>> GetAlertsByStatusAsync(AlertStatus status, CancellationToken ct = default)
        => await _context.Alerts
            .Where(a => a.Status == status)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);
}
