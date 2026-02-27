using AgroSolutions.Alert.Domain.Entities;

namespace AgroSolutions.Alert.Domain.Rules;

/// <summary>
/// Strategy Pattern — cada regra de alerta implementa esta interface.
/// Permite adicionar novas regras sem alterar código existente (OCP).
/// </summary>
public interface IAlertRule
{
    Task<AlertRuleResult?> EvaluateAsync(SensorSnapshot currentReading, IReadOnlyList<SensorSnapshot> recentHistory);
}

public record AlertRuleResult(
    Enums.AlertType Type,
    Enums.AlertSeverity Severity,
    string Description
);
