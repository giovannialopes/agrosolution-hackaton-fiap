using AgroSolutions.Alert.Application.Commands.ResolveAlert;
using AgroSolutions.Alert.Application.DTOs;
using AgroSolutions.Alert.Application.Queries.GetActiveAlerts;
using AgroSolutions.Alert.Application.Queries.GetAlertsByPlot;
using AgroSolutions.Common.API;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroSolutions.Alert.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AlertsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AlertsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Lista todos os alertas ativos.
    /// </summary>
    [HttpGet("active")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<AlertDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveAlerts(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetActiveAlertsQuery(), ct);
        return Ok(ApiResponse<IReadOnlyList<AlertDto>>.Ok(result));
    }

    /// <summary>
    /// Consulta status e alertas de um talhão específico.
    /// </summary>
    [HttpGet("plot/{plotId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PlotStatusDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByPlot(Guid plotId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAlertsByPlotQuery(plotId), ct);
        return Ok(ApiResponse<PlotStatusDto>.Ok(result));
    }

    /// <summary>
    /// Resolve (encerra) um alerta.
    /// </summary>
    [HttpPut("{id:guid}/resolve")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Resolve(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new ResolveAlertCommand(id), ct);
        return Ok(ApiResponse.Ok("Alerta resolvido com sucesso."));
    }
}
