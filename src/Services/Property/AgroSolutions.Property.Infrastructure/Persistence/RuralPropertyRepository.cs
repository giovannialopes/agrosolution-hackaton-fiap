using System.Linq.Expressions;
using AgroSolutions.Property.Domain.Entities;
using AgroSolutions.Property.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions.Property.Infrastructure.Persistence;

public class RuralPropertyRepository : IRuralPropertyRepository
{
    private readonly PropertyDbContext _context;

    public RuralPropertyRepository(PropertyDbContext context)
    {
        _context = context;
    }

    public async Task<RuralProperty?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Properties.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<RuralProperty?> GetByIdWithPlotsAsync(Guid id, CancellationToken ct = default)
        => await _context.Properties
            .Include(p => p.Plots)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<RuralProperty>> GetAllAsync(CancellationToken ct = default)
        => await _context.Properties.Include(p => p.Plots).ToListAsync(ct);

    public async Task<IReadOnlyList<RuralProperty>> FindAsync(Expression<Func<RuralProperty, bool>> predicate, CancellationToken ct = default)
        => await _context.Properties.Include(p => p.Plots).Where(predicate).ToListAsync(ct);

    public async Task<IReadOnlyList<RuralProperty>> GetByOwnerIdAsync(Guid ownerId, CancellationToken ct = default)
        => await _context.Properties
            .Include(p => p.Plots)
            .Where(p => p.OwnerId == ownerId && p.IsActive)
            .ToListAsync(ct);

    public async Task<Plot?> GetPlotByIdAsync(Guid plotId, CancellationToken ct = default)
        => await _context.Plots.FirstOrDefaultAsync(p => p.Id == plotId, ct);

    public async Task AddPlotAsync(Plot plot, CancellationToken ct = default)
        => await _context.Plots.AddAsync(plot, ct);

    public async Task AddAsync(RuralProperty entity, CancellationToken ct = default)
        => await _context.Properties.AddAsync(entity, ct);

    public void Update(RuralProperty entity)
        => _context.Properties.Update(entity);

    public void Delete(RuralProperty entity)
        => _context.Properties.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}
