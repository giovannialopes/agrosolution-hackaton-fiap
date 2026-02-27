using MediatR;

namespace AgroSolutions.Alert.Application.Commands.ResolveAlert;

public record ResolveAlertCommand(Guid AlertId) : IRequest<Unit>;
