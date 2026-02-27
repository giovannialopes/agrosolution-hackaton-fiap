using AgroSolutions.Property.Application.DTOs;
using MediatR;

namespace AgroSolutions.Property.Application.Commands.CreateProperty;

public record CreatePropertyCommand(
    string Name,
    string Location,
    double TotalAreaHectares,
    Guid OwnerId
) : IRequest<PropertyDto>;
