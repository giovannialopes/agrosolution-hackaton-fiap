using MediatR;

namespace AgroSolutions.Property.Application.Commands.DeleteProperty;

public record DeletePropertyCommand(Guid Id, Guid OwnerId) : IRequest<Unit>;
