using AgroSolutions.Common.Domain;
using AgroSolutions.Property.Application.DTOs;
using AgroSolutions.Property.Application.Mappings;
using AgroSolutions.Property.Domain.Repositories;
using MediatR;

namespace AgroSolutions.Property.Application.Commands.UpdatePlot;

public class UpdatePlotHandler : IRequestHandler<UpdatePlotCommand, PlotDto>
{
    private readonly IRuralPropertyRepository _repository;

    public UpdatePlotHandler(IRuralPropertyRepository repository)
    {
        _repository = repository;
    }

    public async Task<PlotDto> Handle(UpdatePlotCommand request, CancellationToken cancellationToken)
    {
        var property = await _repository.GetByIdWithPlotsAsync(request.PropertyId, cancellationToken)
            ?? throw new NotFoundException("Propriedade", request.PropertyId);

        if (property.OwnerId != request.OwnerId)
            throw new UnauthorizedException("Você não tem permissão para alterar talhões desta propriedade.");

        var plot = property.Plots.FirstOrDefault(p => p.Id == request.PlotId)
            ?? throw new NotFoundException("Talhão", request.PlotId);

        plot.Update(request.Name, request.CropType, request.AreaHectares);

        await _repository.SaveChangesAsync(cancellationToken);

        return plot.ToDto();
    }
}
