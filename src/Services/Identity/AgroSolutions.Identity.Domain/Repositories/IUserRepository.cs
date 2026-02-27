using AgroSolutions.Common.Domain;
using AgroSolutions.Identity.Domain.Entities;

namespace AgroSolutions.Identity.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
}
