using AgroSolutions.Common.Domain;
using AgroSolutions.Property.Application.Commands.AddPlot;
using AgroSolutions.Property.Domain.Entities;
using AgroSolutions.Property.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace Property.UnitTests.Application;

public class AddPlotHandlerTests
{
    private readonly Mock<IRuralPropertyRepository> _repoMock;
    private readonly AddPlotHandler _handler;
    private readonly Guid _ownerId = Guid.NewGuid();

    public AddPlotHandlerTests()
    {
        _repoMock = new Mock<IRuralPropertyRepository>();
        _handler = new AddPlotHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldAddPlot()
    {
        var property = RuralProperty.Create("Fazenda", "Local", 100, _ownerId);
        _repoMock.Setup(r => r.GetByIdWithPlotsAsync(property.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(property);
        _repoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var command = new AddPlotCommand(property.Id, "Talhão 1", "Soja", 50, _ownerId);
        var result = await _handler.Handle(command, CancellationToken.None);

        result.Name.Should().Be("Talhão 1");
        result.CropType.Should().Be("Soja");
        result.AreaHectares.Should().Be(50);
    }

    [Fact]
    public async Task Handle_WithWrongOwner_ShouldThrow()
    {
        var property = RuralProperty.Create("Fazenda", "Local", 100, _ownerId);
        _repoMock.Setup(r => r.GetByIdWithPlotsAsync(property.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(property);

        var command = new AddPlotCommand(property.Id, "Talhão 1", "Soja", 50, Guid.NewGuid());
        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Handle_WithNonExistingProperty_ShouldThrow()
    {
        _repoMock.Setup(r => r.GetByIdWithPlotsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((RuralProperty?)null);

        var command = new AddPlotCommand(Guid.NewGuid(), "Talhão 1", "Soja", 50, _ownerId);
        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
