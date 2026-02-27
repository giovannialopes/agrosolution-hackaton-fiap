using AgroSolutions.Identity.Application.DTOs;
using MediatR;

namespace AgroSolutions.Identity.Application.Commands.Login;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<AuthResponse>;
