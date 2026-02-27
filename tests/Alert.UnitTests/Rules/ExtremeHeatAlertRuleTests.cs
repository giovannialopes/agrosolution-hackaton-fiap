using AgroSolutions.Alert.Domain.Entities;
using AgroSolutions.Alert.Domain.Enums;
using AgroSolutions.Alert.Domain.Rules;
using FluentAssertions;

namespace Alert.UnitTests.Rules;

public class ExtremeHeatAlertRuleTests
{
    private readonly ExtremeHeatAlertRule _rule = new();
    private readonly Guid _plotId = Guid.NewGuid();

    [Fact]
    public async Task Evaluate_TempBelow40_ShouldReturnNull()
    {
        var snapshot = SensorSnapshot.Create(_plotId, 50, 35, 0, DateTime.UtcNow);
        var result = await _rule.EvaluateAsync(snapshot, new List<SensorSnapshot>());

        result.Should().BeNull();
    }

    [Fact]
    public async Task Evaluate_TempAbove40_ShouldGenerateAlert()
    {
        var snapshot = SensorSnapshot.Create(_plotId, 50, 42, 0, DateTime.UtcNow);
        var result = await _rule.EvaluateAsync(snapshot, new List<SensorSnapshot>());

        result.Should().NotBeNull();
        result!.Type.Should().Be(AlertType.ExtremeHeat);
        result.Severity.Should().Be(AlertSeverity.Medium);
    }

    [Fact]
    public async Task Evaluate_TempAbove50_ShouldBeCritical()
    {
        var snapshot = SensorSnapshot.Create(_plotId, 50, 52, 0, DateTime.UtcNow);
        var result = await _rule.EvaluateAsync(snapshot, new List<SensorSnapshot>());

        result.Should().NotBeNull();
        result!.Severity.Should().Be(AlertSeverity.Critical);
    }
}
