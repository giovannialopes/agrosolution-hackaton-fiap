using AgroSolutions.Common.API;
using AgroSolutions.SensorIngestion.Application.Commands.IngestBatch;
using AgroSolutions.SensorIngestion.Application.Commands.IngestSensorData;
using AgroSolutions.SensorIngestion.Application.DTOs;
using AgroSolutions.SensorIngestion.Application.Queries.GetReadingsByPlot;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroSolutions.SensorIngestion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SensorsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SensorsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Envia uma leitura de sensor para um talhão.
    /// </summary>
    [HttpPost("readings")]
    [ProducesResponseType(typeof(ApiResponse<SensorReadingDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> IngestReading([FromBody] IngestSensorDataCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<SensorReadingDto>.Ok(result, "Leitura registrada com sucesso."));
    }

    /// <summary>
    /// Envia um lote de leituras de sensores.
    /// </summary>
    [HttpPost("readings/batch")]
    [ProducesResponseType(typeof(ApiResponse<List<SensorReadingDto>>), StatusCodes.Status201Created)]
    public async Task<IActionResult> IngestBatch([FromBody] IngestBatchCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<List<SensorReadingDto>>.Ok(result, $"{result.Count} leituras registradas."));
    }

    /// <summary>
    /// Consulta leituras históricas de um talhão.
    /// </summary>
    [HttpGet("readings")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<SensorReadingDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReadings(
        [FromQuery] Guid plotId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int limit = 100,
        CancellationToken ct = default)
    {
        var query = new GetReadingsByPlotQuery(plotId, from, to, limit);
        var result = await _mediator.Send(query, ct);
        return Ok(ApiResponse<IReadOnlyList<SensorReadingDto>>.Ok(result));
    }
}
