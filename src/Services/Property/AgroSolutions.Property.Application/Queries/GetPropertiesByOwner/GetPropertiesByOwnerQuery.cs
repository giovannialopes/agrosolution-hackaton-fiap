using AgroSolutions.Property.Application.DTOs;
using MediatR;

namespace AgroSolutions.Property.Application.Queries.GetPropertiesByOwner;

public record GetPropertiesByOwnerQuery(Guid OwnerId) : IRequest<IReadOnlyList<PropertySummaryDto>>;
