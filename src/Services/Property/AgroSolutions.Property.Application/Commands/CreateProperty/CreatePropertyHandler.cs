using AgroSolutions.Property.Application.DTOs;
using AgroSolutions.Property.Application.Mappings;
using AgroSolutions.Property.Domain.Entities;
using AgroSolutions.Property.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Property.Application.Commands.CreateProperty;

public class CreatePropertyHandler : IRequestHandler<CreatePropertyCommand, PropertyDto>
{
    private readonly IRuralPropertyRepository _repository;

    public CreatePropertyHandler(IRuralPropertyRepository repository)
    {
        _repository = repository;
    }

    public async Task<PropertyDto> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
    {
        var property = RuralProperty.Create(
            request.Name,
            request.Location,
            request.TotalAreaHectares,
            request.OwnerId);

        await _repository.AddAsync(property, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return property.ToDto();
    }
}
