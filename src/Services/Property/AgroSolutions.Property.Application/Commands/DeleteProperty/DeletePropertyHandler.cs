using AgroSolutions.Common.Domain;
using AgroSolutions.Property.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Property.Application.Commands.DeleteProperty;

public class DeletePropertyHandler : IRequestHandler<DeletePropertyCommand, Unit>
{
    private readonly IRuralPropertyRepository _repository;

    public DeletePropertyHandler(IRuralPropertyRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(DeletePropertyCommand request, CancellationToken cancellationToken)
    {
        var property = await _repository.GetByIdWithPlotsAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Propriedade", request.Id);

        if (property.OwnerId != request.OwnerId)
            throw new UnauthorizedException("Você não tem permissão para remover esta propriedade.");

        property.Deactivate();
        await _repository.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
