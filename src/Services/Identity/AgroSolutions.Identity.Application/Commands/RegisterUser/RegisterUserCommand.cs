using AgroSolutions.Identity.Application.DTOs;
using MediatR;

namespace AgroSolutions.Identity.Application.Commands.RegisterUser;

public record RegisterUserCommand(
    string FullName,
    string Email,
    string Password
) : IRequest<AuthResponse>;
