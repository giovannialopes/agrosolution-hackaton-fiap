using AgroSolutions.Identity.Domain.Entities;

namespace AgroSolutions.Identity.Application.Interfaces;

public interface IJwtTokenGenerator
{
    (string token, DateTime expiresAt) GenerateToken(User user);
}
