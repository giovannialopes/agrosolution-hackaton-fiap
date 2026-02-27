using AgroSolutions.Alert.Domain.Entities;
using AgroSolutions.Alert.Domain.Enums;
using AgroSolutions.Alert.Domain.Rules;
using FluentAssertions;

namespace Alert.UnitTests.Rules;

public class DroughtAlertRuleTests
{
    private readonly DroughtAlertRule _rule = new();
    private readonly Guid _plotId = Guid.NewGuid();

    private SensorSnapshot CreateSnapshot(double moisture, DateTime timestamp)
        => SensorSnapshot.Create(_plotId, moisture, 25, 0, timestamp);

    [Fact]
    public async Task Evaluate_MoistureAboveThreshold_ShouldReturnNull()
    {
        var current = CreateSnapshot(35, DateTime.UtcNow);
        var history = new List<SensorSnapshot> { current };

        var result = await _rule.EvaluateAsync(current, history);
        result.Should().BeNull();
    }

    [Fact]
    public async Task Evaluate_MoistureBelowButWithNormalReadingInWindow_ShouldReturnNull()
    {
        var now = DateTime.UtcNow;
        var current = CreateSnapshot(25, now);
        var history = new List<SensorSnapshot>
        {
            CreateSnapshot(35, now.AddHours(-6)),
            CreateSnapshot(25, now.AddHours(-12)),
            CreateSnapshot(20, now.AddHours(-18))
        };

        var result = await _rule.EvaluateAsync(current, history);
        result.Should().BeNull();
    }

    [Fact]
    public async Task Evaluate_MoistureBelowFor24hPlus_ShouldGenerateAlert()
    {
        var now = DateTime.UtcNow;
        var current = CreateSnapshot(20, now);
        var history = new List<SensorSnapshot>
        {
            CreateSnapshot(20, now.AddHours(-2)),
            CreateSnapshot(25, now.AddHours(-6)),
            CreateSnapshot(28, now.AddHours(-12)),
            CreateSnapshot(22, now.AddHours(-18)),
            CreateSnapshot(15, now.AddHours(-23))
        };

        var result = await _rule.EvaluateAsync(current, history);

        result.Should().NotBeNull();
        result!.Type.Should().Be(AlertType.DroughtWarning);
        result.Description.Should().Contain("Alerta de Seca");
    }

    [Fact]
    public async Task Evaluate_VeryLowMoisture_ShouldBeCritical()
    {
        var now = DateTime.UtcNow;
        var current = CreateSnapshot(5, now);
        var history = new List<SensorSnapshot>
        {
            CreateSnapshot(5, now.AddHours(-6)),
            CreateSnapshot(8, now.AddHours(-12)),
            CreateSnapshot(7, now.AddHours(-18)),
            CreateSnapshot(9, now.AddHours(-23))
        };

        var result = await _rule.EvaluateAsync(current, history);

        result.Should().NotBeNull();
        result!.Severity.Should().Be(AlertSeverity.Critical);
    }

    [Fact]
    public async Task Evaluate_NoHistory_ShouldReturnNull()
    {
        var current = CreateSnapshot(20, DateTime.UtcNow);
        var history = new List<SensorSnapshot>();

        var result = await _rule.EvaluateAsync(current, history);
        result.Should().BeNull();
    }
}
