using AgroSolutions.Alert.Application.DTOs;
using MediatR;

namespace AgroSolutions.Alert.Application.Queries.GetActiveAlerts;

public record GetActiveAlertsQuery : IRequest<IReadOnlyList<AlertDto>>;
