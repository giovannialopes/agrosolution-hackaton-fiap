using AgroSolutions.Property.Application.DTOs;
using AgroSolutions.Property.Application.Mappings;
using AgroSolutions.Property.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Property.Application.Queries.GetPropertiesByOwner;

public class GetPropertiesByOwnerHandler : IRequestHandler<GetPropertiesByOwnerQuery, IReadOnlyList<PropertySummaryDto>>
{
    private readonly IRuralPropertyRepository _repository;

    public GetPropertiesByOwnerHandler(IRuralPropertyRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<PropertySummaryDto>> Handle(GetPropertiesByOwnerQuery request, CancellationToken cancellationToken)
    {
        var properties = await _repository.GetByOwnerIdAsync(request.OwnerId, cancellationToken);
        return properties.Select(p => p.ToSummaryDto()).ToList();
    }
}
