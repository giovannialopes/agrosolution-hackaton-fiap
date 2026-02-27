using AgroSolutions.SensorIngestion.Application.DTOs;
using MediatR;

namespace AgroSolutions.SensorIngestion.Application.Queries.GetReadingsByPlot;

public record GetReadingsByPlotQuery(
    Guid PlotId,
    DateTime? From = null,
    DateTime? To = null,
    int Limit = 100
) : IRequest<IReadOnlyList<SensorReadingDto>>;
