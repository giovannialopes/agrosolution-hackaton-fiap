using AgroSolutions.Common.Domain;
using AgroSolutions.Identity.Application.DTOs;
using AgroSolutions.Identity.Application.Interfaces;
using AgroSolutions.Identity.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Identity.Application.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginHandler(IUserRepository userRepository, IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null)
            throw new UnauthorizedException("E-mail ou senha inválidos.");

        if (!user.IsActive)
            throw new UnauthorizedException("Usuário desativado.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("E-mail ou senha inválidos.");

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponse(
            token,
            expiresAt,
            new UserDto(user.Id, user.FullName, user.Email, user.Role, user.CreatedAt));
    }
}
