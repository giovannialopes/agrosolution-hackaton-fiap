using AgroSolutions.Alert.Domain.Entities;
using AgroSolutions.Alert.Domain.Repositories;
using AgroSolutions.Alert.Domain.Rules;
using Microsoft.Extensions.Logging;
using AlertEntity = AgroSolutions.Alert.Domain.Entities.Alert;

namespace AgroSolutions.Alert.Application.Services;

public class AlertProcessor
{
    private readonly IEnumerable<IAlertRule> _rules;
    private readonly IAlertRepository _alertRepository;
    private readonly ISensorSnapshotRepository _snapshotRepository;
    private readonly ILogger<AlertProcessor> _logger;

    public AlertProcessor(
        IEnumerable<IAlertRule> rules,
        IAlertRepository alertRepository,
        ISensorSnapshotRepository snapshotRepository,
        ILogger<AlertProcessor> logger)
    {
        _rules = rules;
        _alertRepository = alertRepository;
        _snapshotRepository = snapshotRepository;
        _logger = logger;
    }

    public async Task ProcessSensorDataAsync(
        Guid plotId,
        double soilMoisture,
        double temperature,
        double precipitation,
        DateTime readingTimestamp,
        CancellationToken ct = default)
    {
        var snapshot = SensorSnapshot.Create(plotId, soilMoisture, temperature, precipitation, readingTimestamp);
        await _snapshotRepository.AddAsync(snapshot, ct);
        await _snapshotRepository.SaveChangesAsync(ct);

        var historyFrom = readingTimestamp.AddHours(-48);
        var recentHistory = await _snapshotRepository.GetByPlotIdInPeriodAsync(
            plotId, historyFrom, readingTimestamp, ct);

        foreach (var rule in _rules)
        {
            try
            {
                var result = await rule.EvaluateAsync(snapshot, recentHistory);

                if (result is null)
                    continue;

                var existingAlert = await _alertRepository.GetActiveAlertByPlotAndTypeAsync(
                    plotId, result.Type, ct);

                if (existingAlert is not null)
                {
                    _logger.LogDebug(
                        "Alert {AlertType} already active for PlotId {PlotId}, skipping duplicate",
                        result.Type, plotId);
                    continue;
                }

                var alert = AlertEntity.Create(plotId, result.Type, result.Severity, result.Description);
                await _alertRepository.AddAsync(alert, ct);
                await _alertRepository.SaveChangesAsync(ct);

                _logger.LogWarning(
                    "ALERT GENERATED: {AlertType} [{Severity}] for PlotId {PlotId}: {Description}",
                    result.Type, result.Severity, plotId, result.Description);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error evaluating rule {RuleType} for PlotId {PlotId}",
                    rule.GetType().Name, plotId);
            }
        }
    }
}
