using AgroSolutions.Alert.Domain.Entities;
using AgroSolutions.Alert.Domain.Enums;

namespace AgroSolutions.Alert.Domain.Rules;

/// <summary>
/// Regra principal do hackathon:
/// Se umidade do solo < 30% por mais de 24 horas → Alerta de Seca
/// </summary>
public class DroughtAlertRule : IAlertRule
{
    private const double MoistureThreshold = 30.0;
    private const int HoursThreshold = 24;

    public Task<AlertRuleResult?> EvaluateAsync(SensorSnapshot currentReading, IReadOnlyList<SensorSnapshot> recentHistory)
    {
        if (currentReading.SoilMoisture >= MoistureThreshold)
            return Task.FromResult<AlertRuleResult?>(null);

        var cutoff = currentReading.ReadingTimestamp.AddHours(-HoursThreshold);
        var readingsInWindow = recentHistory
            .Where(r => r.ReadingTimestamp >= cutoff)
            .ToList();

        if (readingsInWindow.Count == 0)
            return Task.FromResult<AlertRuleResult?>(null);

        var allBelowThreshold = readingsInWindow.All(r => r.SoilMoisture < MoistureThreshold);

        if (!allBelowThreshold)
            return Task.FromResult<AlertRuleResult?>(null);

        var avgMoisture = readingsInWindow.Average(r => r.SoilMoisture);
        var severity = avgMoisture switch
        {
            < 10 => AlertSeverity.Critical,
            < 20 => AlertSeverity.High,
            _ => AlertSeverity.Medium
        };

        var result = new AlertRuleResult(
            AlertType.DroughtWarning,
            severity,
            $"Alerta de Seca: Umidade do solo abaixo de {MoistureThreshold}% nas últimas {HoursThreshold}h. " +
            $"Média atual: {avgMoisture:F1}%. Leituras analisadas: {readingsInWindow.Count}.");

        return Task.FromResult<AlertRuleResult?>(result);
    }
}
