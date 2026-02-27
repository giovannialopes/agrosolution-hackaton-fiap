using AgroSolutions.Common.Domain;
using AgroSolutions.Property.Application.DTOs;
using AgroSolutions.Property.Application.Mappings;
using AgroSolutions.Property.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Property.Application.Commands.AddPlot;

public class AddPlotHandler : IRequestHandler<AddPlotCommand, PlotDto>
{
    private readonly IRuralPropertyRepository _repository;

    public AddPlotHandler(IRuralPropertyRepository repository)
    {
        _repository = repository;
    }

    public async Task<PlotDto> Handle(AddPlotCommand request, CancellationToken cancellationToken)
    {
        var property = await _repository.GetByIdWithPlotsAsync(request.PropertyId, cancellationToken)
            ?? throw new NotFoundException("Propriedade", request.PropertyId);

        if (property.OwnerId != request.OwnerId)
            throw new UnauthorizedException("Você não tem permissão para adicionar talhões a esta propriedade.");

        var plot = property.AddPlot(request.Name, request.CropType, request.AreaHectares);

        await _repository.AddPlotAsync(plot, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return plot.ToDto();
    }
}
