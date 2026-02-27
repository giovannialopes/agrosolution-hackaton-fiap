using AgroSolutions.Common.Domain;
using AgroSolutions.Property.Domain.Entities;
using FluentAssertions;

namespace Property.UnitTests.Domain;

public class RuralPropertyTests
{
    private readonly Guid _ownerId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_ShouldCreateProperty()
    {
        var property = RuralProperty.Create("Fazenda Sol", "Ribeirão Preto - SP", 500, _ownerId);

        property.Name.Should().Be("Fazenda Sol");
        property.Location.Should().Be("Ribeirão Preto - SP");
        property.TotalAreaHectares.Should().Be(500);
        property.OwnerId.Should().Be(_ownerId);
        property.IsActive.Should().BeTrue();
        property.Plots.Should().BeEmpty();
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrow()
    {
        var act = () => RuralProperty.Create("", "Local", 100, _ownerId);
        act.Should().Throw<DomainException>().WithMessage("*Nome*");
    }

    [Fact]
    public void Create_WithZeroArea_ShouldThrow()
    {
        var act = () => RuralProperty.Create("Fazenda", "Local", 0, _ownerId);
        act.Should().Throw<DomainException>().WithMessage("*Área*");
    }

    [Fact]
    public void Create_WithEmptyOwner_ShouldThrow()
    {
        var act = () => RuralProperty.Create("Fazenda", "Local", 100, Guid.Empty);
        act.Should().Throw<DomainException>().WithMessage("*Proprietário*");
    }

    [Fact]
    public void AddPlot_WithValidData_ShouldAddPlot()
    {
        var property = RuralProperty.Create("Fazenda", "Local", 100, _ownerId);
        var plot = property.AddPlot("Talhão 1", "Soja", 50);

        property.Plots.Should().HaveCount(1);
        plot.Name.Should().Be("Talhão 1");
        plot.CropType.Should().Be("Soja");
        plot.AreaHectares.Should().Be(50);
    }

    [Fact]
    public void AddPlot_ExceedingArea_ShouldThrow()
    {
        var property = RuralProperty.Create("Fazenda", "Local", 100, _ownerId);
        property.AddPlot("Talhão 1", "Soja", 80);

        var act = () => property.AddPlot("Talhão 2", "Milho", 30);
        act.Should().Throw<DomainException>().WithMessage("*excede*");
    }

    [Fact]
    public void AddPlot_MultipleWithinLimit_ShouldSucceed()
    {
        var property = RuralProperty.Create("Fazenda", "Local", 100, _ownerId);
        property.AddPlot("Talhão 1", "Soja", 40);
        property.AddPlot("Talhão 2", "Milho", 30);
        property.AddPlot("Talhão 3", "Café", 30);

        property.Plots.Should().HaveCount(3);
    }

    [Fact]
    public void RemovePlot_Existing_ShouldDeactivate()
    {
        var property = RuralProperty.Create("Fazenda", "Local", 100, _ownerId);
        var plot = property.AddPlot("Talhão 1", "Soja", 50);

        property.RemovePlot(plot.Id);

        property.Plots.First().IsActive.Should().BeFalse();
    }

    [Fact]
    public void RemovePlot_NonExisting_ShouldThrow()
    {
        var property = RuralProperty.Create("Fazenda", "Local", 100, _ownerId);

        var act = () => property.RemovePlot(Guid.NewGuid());
        act.Should().Throw<NotFoundException>();
    }

    [Fact]
    public void Deactivate_ShouldDeactivatePropertyAndPlots()
    {
        var property = RuralProperty.Create("Fazenda", "Local", 100, _ownerId);
        property.AddPlot("Talhão 1", "Soja", 50);

        property.Deactivate();

        property.IsActive.Should().BeFalse();
        property.Plots.All(p => !p.IsActive).Should().BeTrue();
    }

    [Fact]
    public void Update_WithValidData_ShouldUpdate()
    {
        var property = RuralProperty.Create("Fazenda", "Local", 100, _ownerId);
        property.Update("Fazenda Nova", "Novo Local", 200);

        property.Name.Should().Be("Fazenda Nova");
        property.Location.Should().Be("Novo Local");
        property.TotalAreaHectares.Should().Be(200);
        property.UpdatedAt.Should().NotBeNull();
    }
}
