using AgroSolutions.Common.Domain;
using AgroSolutions.Property.Application.DTOs;
using AgroSolutions.Property.Application.Mappings;
using AgroSolutions.Property.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Property.Application.Commands.UpdateProperty;

public class UpdatePropertyHandler : IRequestHandler<UpdatePropertyCommand, PropertyDto>
{
    private readonly IRuralPropertyRepository _repository;

    public UpdatePropertyHandler(IRuralPropertyRepository repository)
    {
        _repository = repository;
    }

    public async Task<PropertyDto> Handle(UpdatePropertyCommand request, CancellationToken cancellationToken)
    {
        var property = await _repository.GetByIdWithPlotsAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Propriedade", request.Id);

        if (property.OwnerId != request.OwnerId)
            throw new UnauthorizedException("Você não tem permissão para alterar esta propriedade.");

        property.Update(request.Name, request.Location, request.TotalAreaHectares);

        await _repository.SaveChangesAsync(cancellationToken);

        return property.ToDto();
    }
}
