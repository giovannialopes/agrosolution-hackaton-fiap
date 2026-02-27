using System.Linq.Expressions;
using AgroSolutions.Identity.Domain.Entities;
using AgroSolutions.Identity.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions.Identity.Infrastructure.Persistence;

public class UserRepository : IUserRepository
{
    private readonly IdentityDbContext _context;

    public UserRepository(IdentityDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default)
        => await _context.Users.ToListAsync(ct);

    public async Task<IReadOnlyList<User>> FindAsync(Expression<Func<User, bool>> predicate, CancellationToken ct = default)
        => await _context.Users.Where(predicate).ToListAsync(ct);

    public async Task AddAsync(User entity, CancellationToken ct = default)
        => await _context.Users.AddAsync(entity, ct);

    public void Update(User entity)
        => _context.Users.Update(entity);

    public void Delete(User entity)
        => _context.Users.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await _context.Users.FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), ct);

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
        => await _context.Users.AnyAsync(u => u.Email == email.ToLowerInvariant(), ct);
}
