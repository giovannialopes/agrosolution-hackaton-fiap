using AgroSolutions.Common.Domain;
using AgroSolutions.Identity.Application.Commands.Login;
using AgroSolutions.Identity.Application.Interfaces;
using AgroSolutions.Identity.Domain.Entities;
using AgroSolutions.Identity.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace Identity.UnitTests.Application;

public class LoginHandlerTests
{
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IJwtTokenGenerator> _jwtMock;
    private readonly LoginHandler _handler;

    public LoginHandlerTests()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _jwtMock = new Mock<IJwtTokenGenerator>();
        _handler = new LoginHandler(_userRepoMock.Object, _jwtMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ShouldReturnToken()
    {
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Senha123");
        var user = User.Create("João", "joao@email.com", passwordHash);

        _userRepoMock.Setup(r => r.GetByEmailAsync("joao@email.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _jwtMock.Setup(j => j.GenerateToken(user))
            .Returns(("token-valido", DateTime.UtcNow.AddHours(1)));

        var command = new LoginCommand("joao@email.com", "Senha123");
        var result = await _handler.Handle(command, CancellationToken.None);

        result.Token.Should().Be("token-valido");
        result.User.Email.Should().Be("joao@email.com");
    }

    [Fact]
    public async Task Handle_WithInvalidEmail_ShouldThrowUnauthorized()
    {
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var command = new LoginCommand("naoexiste@email.com", "Senha123");
        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Handle_WithWrongPassword_ShouldThrowUnauthorized()
    {
        var user = User.Create("João", "joao@email.com", BCrypt.Net.BCrypt.HashPassword("CorretaSenha"));

        _userRepoMock.Setup(r => r.GetByEmailAsync("joao@email.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var command = new LoginCommand("joao@email.com", "SenhaErrada");
        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Handle_WithDeactivatedUser_ShouldThrowUnauthorized()
    {
        var user = User.Create("João", "joao@email.com", BCrypt.Net.BCrypt.HashPassword("Senha123"));
        user.Deactivate();

        _userRepoMock.Setup(r => r.GetByEmailAsync("joao@email.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var command = new LoginCommand("joao@email.com", "Senha123");
        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*desativado*");
    }
}
