using AgroSolutions.SensorIngestion.Application.DTOs;
using AgroSolutions.SensorIngestion.Application.Mappings;
using AgroSolutions.SensorIngestion.Domain.Repositories;
using MediatR;

namespace AgroSolutions.SensorIngestion.Application.Queries.GetReadingsByPlot;

public class GetReadingsByPlotHandler : IRequestHandler<GetReadingsByPlotQuery, IReadOnlyList<SensorReadingDto>>
{
    private readonly ISensorReadingRepository _repository;

    public GetReadingsByPlotHandler(ISensorReadingRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<SensorReadingDto>> Handle(GetReadingsByPlotQuery request, CancellationToken cancellationToken)
    {
        var readings = await _repository.GetByPlotIdAsync(
            request.PlotId,
            request.From,
            request.To,
            request.Limit,
            cancellationToken);

        return readings.Select(r => r.ToDto()).ToList();
    }
}
