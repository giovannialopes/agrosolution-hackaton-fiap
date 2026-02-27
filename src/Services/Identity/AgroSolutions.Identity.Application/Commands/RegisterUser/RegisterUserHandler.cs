using AgroSolutions.Common.Domain;
using AgroSolutions.Identity.Application.DTOs;
using AgroSolutions.Identity.Application.Interfaces;
using AgroSolutions.Identity.Domain.Entities;
using AgroSolutions.Identity.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Identity.Application.Commands.RegisterUser;

public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public RegisterUserHandler(IUserRepository userRepository, IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            throw new DomainException("Já existe um usuário cadastrado com este e-mail.");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var user = User.Create(request.FullName, request.Email, passwordHash);

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        var (token, expiresAt) = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponse(
            token,
            expiresAt,
            new UserDto(user.Id, user.FullName, user.Email, user.Role, user.CreatedAt));
    }
}
