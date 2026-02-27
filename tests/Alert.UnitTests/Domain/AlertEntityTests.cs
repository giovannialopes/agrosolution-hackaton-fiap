using AgroSolutions.Alert.Domain.Entities;
using AgroSolutions.Alert.Domain.Enums;
using AgroSolutions.Common.Domain;
using FluentAssertions;

namespace Alert.UnitTests.Domain;

public class AlertEntityTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateAlert()
    {
        var plotId = Guid.NewGuid();
        var alert = AgroSolutions.Alert.Domain.Entities.Alert.Create(
            plotId, AlertType.DroughtWarning, AlertSeverity.High, "Seca detectada");

        alert.PlotId.Should().Be(plotId);
        alert.Type.Should().Be(AlertType.DroughtWarning);
        alert.Severity.Should().Be(AlertSeverity.High);
        alert.Status.Should().Be(AlertStatus.Active);
        alert.Description.Should().Be("Seca detectada");
    }

    [Fact]
    public void Create_WithEmptyPlotId_ShouldThrow()
    {
        var act = () => AgroSolutions.Alert.Domain.Entities.Alert.Create(
            Guid.Empty, AlertType.DroughtWarning, AlertSeverity.High, "Desc");
        act.Should().Throw<DomainException>().WithMessage("*Talhão*");
    }

    [Fact]
    public void Create_WithEmptyDescription_ShouldThrow()
    {
        var act = () => AgroSolutions.Alert.Domain.Entities.Alert.Create(
            Guid.NewGuid(), AlertType.DroughtWarning, AlertSeverity.High, "");
        act.Should().Throw<DomainException>().WithMessage("*Descrição*");
    }

    [Fact]
    public void Acknowledge_ActiveAlert_ShouldChangeStatus()
    {
        var alert = AgroSolutions.Alert.Domain.Entities.Alert.Create(
            Guid.NewGuid(), AlertType.DroughtWarning, AlertSeverity.High, "Desc");
        alert.Acknowledge();

        alert.Status.Should().Be(AlertStatus.Acknowledged);
    }

    [Fact]
    public void Acknowledge_NonActiveAlert_ShouldThrow()
    {
        var alert = AgroSolutions.Alert.Domain.Entities.Alert.Create(
            Guid.NewGuid(), AlertType.DroughtWarning, AlertSeverity.High, "Desc");
        alert.Resolve();

        var act = () => alert.Acknowledge();
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Resolve_ActiveAlert_ShouldResolve()
    {
        var alert = AgroSolutions.Alert.Domain.Entities.Alert.Create(
            Guid.NewGuid(), AlertType.DroughtWarning, AlertSeverity.High, "Desc");
        alert.Resolve();

        alert.Status.Should().Be(AlertStatus.Resolved);
        alert.ResolvedAt.Should().NotBeNull();
    }

    [Fact]
    public void Resolve_AlreadyResolved_ShouldThrow()
    {
        var alert = AgroSolutions.Alert.Domain.Entities.Alert.Create(
            Guid.NewGuid(), AlertType.DroughtWarning, AlertSeverity.High, "Desc");
        alert.Resolve();

        var act = () => alert.Resolve();
        act.Should().Throw<DomainException>().WithMessage("*resolvido*");
    }
}
