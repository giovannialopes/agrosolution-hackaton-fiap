using AgroSolutions.Property.Application.DTOs;
using MediatR;

namespace AgroSolutions.Property.Application.Commands.AddPlot;

public record AddPlotCommand(
    Guid PropertyId,
    string Name,
    string CropType,
    double AreaHectares,
    Guid OwnerId
) : IRequest<PlotDto>;
