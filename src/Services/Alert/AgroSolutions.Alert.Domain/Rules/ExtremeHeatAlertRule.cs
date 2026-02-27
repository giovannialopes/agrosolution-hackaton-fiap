using AgroSolutions.Alert.Domain.Entities;
using AgroSolutions.Alert.Domain.Enums;

namespace AgroSolutions.Alert.Domain.Rules;

/// <summary>
/// Regra adicional: Temperatura acima de 40°C → Alerta de Calor Extremo
/// </summary>
public class ExtremeHeatAlertRule : IAlertRule
{
    private const double TempThreshold = 40.0;

    public Task<AlertRuleResult?> EvaluateAsync(SensorSnapshot currentReading, IReadOnlyList<SensorSnapshot> recentHistory)
    {
        if (currentReading.Temperature < TempThreshold)
            return Task.FromResult<AlertRuleResult?>(null);

        var severity = currentReading.Temperature switch
        {
            > 50 => AlertSeverity.Critical,
            > 45 => AlertSeverity.High,
            _ => AlertSeverity.Medium
        };

        var result = new AlertRuleResult(
            AlertType.ExtremeHeat,
            severity,
            $"Alerta de Calor Extremo: Temperatura de {currentReading.Temperature:F1}°C detectada.");

        return Task.FromResult<AlertRuleResult?>(result);
    }
}
