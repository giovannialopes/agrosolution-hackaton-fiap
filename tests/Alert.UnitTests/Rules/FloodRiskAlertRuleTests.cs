using AgroSolutions.Alert.Domain.Entities;
using AgroSolutions.Alert.Domain.Enums;
using AgroSolutions.Alert.Domain.Rules;
using FluentAssertions;

namespace Alert.UnitTests.Rules;

public class FloodRiskAlertRuleTests
{
    private readonly FloodRiskAlertRule _rule = new();
    private readonly Guid _plotId = Guid.NewGuid();

    [Fact]
    public async Task Evaluate_PrecipBelow100_ShouldReturnNull()
    {
        var snapshot = SensorSnapshot.Create(_plotId, 50, 25, 80, DateTime.UtcNow);
        var result = await _rule.EvaluateAsync(snapshot, new List<SensorSnapshot>());

        result.Should().BeNull();
    }

    [Fact]
    public async Task Evaluate_PrecipAbove100_ShouldGenerateAlert()
    {
        var snapshot = SensorSnapshot.Create(_plotId, 50, 25, 120, DateTime.UtcNow);
        var result = await _rule.EvaluateAsync(snapshot, new List<SensorSnapshot>());

        result.Should().NotBeNull();
        result!.Type.Should().Be(AlertType.FloodRisk);
        result.Severity.Should().Be(AlertSeverity.Medium);
    }

    [Fact]
    public async Task Evaluate_PrecipAbove200_ShouldBeCritical()
    {
        var snapshot = SensorSnapshot.Create(_plotId, 50, 25, 250, DateTime.UtcNow);
        var result = await _rule.EvaluateAsync(snapshot, new List<SensorSnapshot>());

        result.Should().NotBeNull();
        result!.Severity.Should().Be(AlertSeverity.Critical);
    }
}
