namespace AgroSolutions.Identity.Application.DTOs;

public record AuthResponse(
    string Token,
    DateTime ExpiresAt,
    UserDto User
);

public record UserDto(
    Guid Id,
    string FullName,
    string Email,
    string Role,
    DateTime CreatedAt
);
