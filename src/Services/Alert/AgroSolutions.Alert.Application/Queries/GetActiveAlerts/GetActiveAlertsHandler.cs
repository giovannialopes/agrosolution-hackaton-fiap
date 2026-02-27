using AgroSolutions.Alert.Application.DTOs;
using AgroSolutions.Alert.Application.Mappings;
using AgroSolutions.Alert.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Alert.Application.Queries.GetActiveAlerts;

public class GetActiveAlertsHandler : IRequestHandler<GetActiveAlertsQuery, IReadOnlyList<AlertDto>>
{
    private readonly IAlertRepository _repository;

    public GetActiveAlertsHandler(IAlertRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<AlertDto>> Handle(GetActiveAlertsQuery request, CancellationToken cancellationToken)
    {
        var alerts = await _repository.GetActiveAlertsAsync(cancellationToken);
        return alerts.Select(a => a.ToDto()).ToList();
    }
}
