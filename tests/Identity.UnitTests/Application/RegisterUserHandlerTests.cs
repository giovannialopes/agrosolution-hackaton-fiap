using AgroSolutions.Common.Domain;
using AgroSolutions.Identity.Application.Commands.RegisterUser;
using AgroSolutions.Identity.Application.Interfaces;
using AgroSolutions.Identity.Domain.Entities;
using AgroSolutions.Identity.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace Identity.UnitTests.Application;

public class RegisterUserHandlerTests
{
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IJwtTokenGenerator> _jwtMock;
    private readonly RegisterUserHandler _handler;

    public RegisterUserHandlerTests()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _jwtMock = new Mock<IJwtTokenGenerator>();
        _handler = new RegisterUserHandler(_userRepoMock.Object, _jwtMock.Object);
    }

    [Fact]
    public async Task Handle_WithNewUser_ShouldRegisterAndReturnToken()
    {
        _userRepoMock.Setup(r => r.ExistsByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _userRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _jwtMock.Setup(j => j.GenerateToken(It.IsAny<User>()))
            .Returns(("fake-token", DateTime.UtcNow.AddHours(1)));

        var command = new RegisterUserCommand("João Silva", "joao@email.com", "Senha123");
        var result = await _handler.Handle(command, CancellationToken.None);

        result.Token.Should().Be("fake-token");
        result.User.FullName.Should().Be("João Silva");
        result.User.Email.Should().Be("joao@email.com");

        _userRepoMock.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        _userRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithExistingEmail_ShouldThrowDomainException()
    {
        _userRepoMock.Setup(r => r.ExistsByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var command = new RegisterUserCommand("João", "existente@email.com", "Senha123");
        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*e-mail*");
    }
}
