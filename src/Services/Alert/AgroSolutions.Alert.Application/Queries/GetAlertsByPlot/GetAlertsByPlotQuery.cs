using AgroSolutions.Alert.Application.DTOs;
using MediatR;

namespace AgroSolutions.Alert.Application.Queries.GetAlertsByPlot;

public record GetAlertsByPlotQuery(Guid PlotId) : IRequest<PlotStatusDto>;
