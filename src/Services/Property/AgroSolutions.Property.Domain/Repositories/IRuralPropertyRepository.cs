using AgroSolutions.Common.Domain;
using AgroSolutions.Property.Domain.Entities;

namespace AgroSolutions.Property.Domain.Repositories;

public interface IRuralPropertyRepository : IRepository<RuralProperty>
{
    Task<IReadOnlyList<RuralProperty>> GetByOwnerIdAsync(Guid ownerId, CancellationToken ct = default);
    Task<RuralProperty?> GetByIdWithPlotsAsync(Guid id, CancellationToken ct = default);
    Task<Plot?> GetPlotByIdAsync(Guid plotId, CancellationToken ct = default);
    Task AddPlotAsync(Plot plot, CancellationToken ct = default);
}
