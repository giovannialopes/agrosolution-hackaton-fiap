using AgroSolutions.Property.Application.DTOs;
using MediatR;

namespace AgroSolutions.Property.Application.Commands.UpdateProperty;

public record UpdatePropertyCommand(
    Guid Id,
    string Name,
    string Location,
    double TotalAreaHectares,
    Guid OwnerId
) : IRequest<PropertyDto>;
