using AgroSolutions.Property.Application.DTOs;
using MediatR;

namespace AgroSolutions.Property.Application.Commands.UpdatePlot;

public record UpdatePlotCommand(
    Guid PropertyId,
    Guid PlotId,
    string Name,
    string CropType,
    double AreaHectares,
    Guid OwnerId
) : IRequest<PlotDto>;
