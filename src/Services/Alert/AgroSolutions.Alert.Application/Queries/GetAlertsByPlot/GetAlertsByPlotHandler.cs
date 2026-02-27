using AgroSolutions.Alert.Application.DTOs;
using AgroSolutions.Alert.Application.Mappings;
using AgroSolutions.Alert.Domain.Enums;
using AgroSolutions.Alert.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Alert.Application.Queries.GetAlertsByPlot;

public class GetAlertsByPlotHandler : IRequestHandler<GetAlertsByPlotQuery, PlotStatusDto>
{
    private readonly IAlertRepository _repository;

    public GetAlertsByPlotHandler(IAlertRepository repository)
    {
        _repository = repository;
    }

    public async Task<PlotStatusDto> Handle(GetAlertsByPlotQuery request, CancellationToken cancellationToken)
    {
        var alerts = await _repository.GetByPlotIdAsync(request.PlotId, cancellationToken);

        var activeAlerts = alerts
            .Where(a => a.Status != AlertStatus.Resolved)
            .Select(a => a.ToDto())
            .ToList();

        var status = activeAlerts.Count == 0
            ? "Normal"
            : activeAlerts.Any(a => a.Severity is "Critical" or "High")
                ? activeAlerts.First(a => a.Severity is "Critical" or "High").Type
                : activeAlerts.First().Type;

        return new PlotStatusDto(
            request.PlotId,
            status,
            activeAlerts.Count,
            activeAlerts
        );
    }
}
