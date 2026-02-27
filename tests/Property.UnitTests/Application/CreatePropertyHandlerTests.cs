using AgroSolutions.Property.Application.Commands.CreateProperty;
using AgroSolutions.Property.Domain.Entities;
using AgroSolutions.Property.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace Property.UnitTests.Application;

public class CreatePropertyHandlerTests
{
    private readonly Mock<IRuralPropertyRepository> _repoMock;
    private readonly CreatePropertyHandler _handler;

    public CreatePropertyHandlerTests()
    {
        _repoMock = new Mock<IRuralPropertyRepository>();
        _handler = new CreatePropertyHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldCreateProperty()
    {
        _repoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var command = new CreatePropertyCommand("Fazenda Sol", "Ribeirão Preto - SP", 500, Guid.NewGuid());
        var result = await _handler.Handle(command, CancellationToken.None);

        result.Name.Should().Be("Fazenda Sol");
        result.Location.Should().Be("Ribeirão Preto - SP");
        result.TotalAreaHectares.Should().Be(500);
        result.Plots.Should().BeEmpty();

        _repoMock.Verify(r => r.AddAsync(It.IsAny<RuralProperty>(), It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
