using AgroSolutions.Common.Domain;
using AgroSolutions.Property.Application.DTOs;
using AgroSolutions.Property.Application.Mappings;
using AgroSolutions.Property.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Property.Application.Queries.GetPropertyById;

public class GetPropertyByIdHandler : IRequestHandler<GetPropertyByIdQuery, PropertyDto>
{
    private readonly IRuralPropertyRepository _repository;

    public GetPropertyByIdHandler(IRuralPropertyRepository repository)
    {
        _repository = repository;
    }

    public async Task<PropertyDto> Handle(GetPropertyByIdQuery request, CancellationToken cancellationToken)
    {
        var property = await _repository.GetByIdWithPlotsAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Propriedade", request.Id);

        if (property.OwnerId != request.OwnerId)
            throw new UnauthorizedException("Você não tem permissão para visualizar esta propriedade.");

        return property.ToDto();
    }
}
