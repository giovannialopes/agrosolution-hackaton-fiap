using AgroSolutions.Common.Domain;
using AgroSolutions.Identity.Domain.Entities;
using FluentAssertions;

namespace Identity.UnitTests.Domain;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateUser()
    {
        var user = User.Create("João Silva", "joao@email.com", "hashedpassword");

        user.FullName.Should().Be("João Silva");
        user.Email.Should().Be("joao@email.com");
        user.PasswordHash.Should().Be("hashedpassword");
        user.Role.Should().Be("Produtor");
        user.IsActive.Should().BeTrue();
        user.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowDomainException()
    {
        var act = () => User.Create("", "joao@email.com", "hash");
        act.Should().Throw<DomainException>().WithMessage("*Nome*");
    }

    [Fact]
    public void Create_WithEmptyEmail_ShouldThrowDomainException()
    {
        var act = () => User.Create("João", "", "hash");
        act.Should().Throw<DomainException>().WithMessage("*E-mail*");
    }

    [Fact]
    public void Create_WithEmptyPassword_ShouldThrowDomainException()
    {
        var act = () => User.Create("João", "joao@email.com", "");
        act.Should().Throw<DomainException>().WithMessage("*Senha*");
    }

    [Fact]
    public void Create_ShouldNormalizeEmail()
    {
        var user = User.Create("João", "JOAO@Email.COM", "hash");
        user.Email.Should().Be("joao@email.com");
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveFalse()
    {
        var user = User.Create("João", "joao@email.com", "hash");
        user.Deactivate();

        user.IsActive.Should().BeFalse();
        user.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void UpdatePassword_WithValidHash_ShouldUpdate()
    {
        var user = User.Create("João", "joao@email.com", "oldhash");
        user.UpdatePassword("newhash");

        user.PasswordHash.Should().Be("newhash");
        user.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void UpdatePassword_WithEmptyHash_ShouldThrow()
    {
        var user = User.Create("João", "joao@email.com", "hash");
        var act = () => user.UpdatePassword("");
        act.Should().Throw<DomainException>();
    }
}
