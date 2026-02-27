using AgroSolutions.Alert.Application.Services;
using AgroSolutions.Alert.Domain.Entities;
using AgroSolutions.Alert.Domain.Enums;
using AgroSolutions.Alert.Domain.Repositories;
using AgroSolutions.Alert.Domain.Rules;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using AlertEntity = AgroSolutions.Alert.Domain.Entities.Alert;

namespace Alert.UnitTests.Application;

public class AlertProcessorTests
{
    private readonly Mock<IAlertRepository> _alertRepoMock;
    private readonly Mock<ISensorSnapshotRepository> _snapshotRepoMock;
    private readonly Mock<ILogger<AlertProcessor>> _loggerMock;
    private readonly Guid _plotId = Guid.NewGuid();

    public AlertProcessorTests()
    {
        _alertRepoMock = new Mock<IAlertRepository>();
        _snapshotRepoMock = new Mock<ISensorSnapshotRepository>();
        _loggerMock = new Mock<ILogger<AlertProcessor>>();
    }

    private AlertProcessor CreateProcessor(params IAlertRule[] rules)
        => new(rules, _alertRepoMock.Object, _snapshotRepoMock.Object, _loggerMock.Object);

    [Fact]
    public async Task Process_DroughtCondition_ShouldCreateAlert()
    {
        var now = DateTime.UtcNow;
        var history = Enumerable.Range(0, 25)
            .Select(i => SensorSnapshot.Create(_plotId, 20, 25, 0, now.AddHours(-i)))
            .ToList();

        _snapshotRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _snapshotRepoMock.Setup(r => r.GetByPlotIdInPeriodAsync(
                _plotId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(history);

        _alertRepoMock.Setup(r => r.GetActiveAlertByPlotAndTypeAsync(
                _plotId, AlertType.DroughtWarning, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AlertEntity?)null);
        _alertRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var processor = CreateProcessor(new DroughtAlertRule());

        await processor.ProcessSensorDataAsync(_plotId, 20, 25, 0, now);

        _alertRepoMock.Verify(r => r.AddAsync(It.IsAny<AlertEntity>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Process_DuplicateAlert_ShouldNotCreateNew()
    {
        var now = DateTime.UtcNow;
        var history = Enumerable.Range(0, 25)
            .Select(i => SensorSnapshot.Create(_plotId, 20, 25, 0, now.AddHours(-i)))
            .ToList();

        _snapshotRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _snapshotRepoMock.Setup(r => r.GetByPlotIdInPeriodAsync(
                _plotId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(history);

        var existingAlert = AlertEntity.Create(_plotId, AlertType.DroughtWarning, AlertSeverity.High, "Existing");
        _alertRepoMock.Setup(r => r.GetActiveAlertByPlotAndTypeAsync(
                _plotId, AlertType.DroughtWarning, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingAlert);

        var processor = CreateProcessor(new DroughtAlertRule());

        await processor.ProcessSensorDataAsync(_plotId, 20, 25, 0, now);

        _alertRepoMock.Verify(r => r.AddAsync(It.IsAny<AlertEntity>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Process_NormalConditions_ShouldNotCreateAlert()
    {
        var now = DateTime.UtcNow;

        _snapshotRepoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _snapshotRepoMock.Setup(r => r.GetByPlotIdInPeriodAsync(
                _plotId, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<SensorSnapshot>());

        var processor = CreateProcessor(new DroughtAlertRule(), new ExtremeHeatAlertRule(), new FloodRiskAlertRule());

        await processor.ProcessSensorDataAsync(_plotId, 50, 25, 10, now);

        _alertRepoMock.Verify(r => r.AddAsync(It.IsAny<AlertEntity>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
