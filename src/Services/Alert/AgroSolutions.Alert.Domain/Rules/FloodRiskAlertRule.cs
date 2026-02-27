using AgroSolutions.Alert.Domain.Entities;
using AgroSolutions.Alert.Domain.Enums;

namespace AgroSolutions.Alert.Domain.Rules;

/// <summary>
/// Regra adicional: Precipitação acima de 100mm → Risco de Inundação
/// </summary>
public class FloodRiskAlertRule : IAlertRule
{
    private const double PrecipitationThreshold = 100.0;

    public Task<AlertRuleResult?> EvaluateAsync(SensorSnapshot currentReading, IReadOnlyList<SensorSnapshot> recentHistory)
    {
        if (currentReading.Precipitation < PrecipitationThreshold)
            return Task.FromResult<AlertRuleResult?>(null);

        var severity = currentReading.Precipitation switch
        {
            > 200 => AlertSeverity.Critical,
            > 150 => AlertSeverity.High,
            _ => AlertSeverity.Medium
        };

        var result = new AlertRuleResult(
            AlertType.FloodRisk,
            severity,
            $"Risco de Inundação: Precipitação de {currentReading.Precipitation:F1}mm detectada.");

        return Task.FromResult<AlertRuleResult?>(result);
    }
}
