using AgroSolutions.Common.Domain;
using AgroSolutions.Alert.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Alert.Application.Commands.ResolveAlert;

public class ResolveAlertHandler : IRequestHandler<ResolveAlertCommand, Unit>
{
    private readonly IAlertRepository _repository;

    public ResolveAlertHandler(IAlertRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(ResolveAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = await _repository.GetByIdAsync(request.AlertId, cancellationToken)
            ?? throw new NotFoundException("Alerta", request.AlertId);

        alert.Resolve();

        _repository.Update(alert);
        await _repository.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
