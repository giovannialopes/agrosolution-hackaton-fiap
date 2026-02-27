using AgroSolutions.Property.Application.DTOs;
using MediatR;

namespace AgroSolutions.Property.Application.Queries.GetPropertyById;

public record GetPropertyByIdQuery(Guid Id, Guid OwnerId) : IRequest<PropertyDto>;
