using AgroSolutions.Common.API;
using AgroSolutions.Property.API.Extensions;
using AgroSolutions.Property.Application.Commands.AddPlot;
using AgroSolutions.Property.Application.Commands.CreateProperty;
using AgroSolutions.Property.Application.Commands.DeleteProperty;
using AgroSolutions.Property.Application.Commands.UpdatePlot;
using AgroSolutions.Property.Application.Commands.UpdateProperty;
using AgroSolutions.Property.Application.DTOs;
using AgroSolutions.Property.Application.Queries.GetPropertiesByOwner;
using AgroSolutions.Property.Application.Queries.GetPropertyById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroSolutions.Property.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PropertiesController : ControllerBase
{
    private readonly IMediator _mediator;

    public PropertiesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Lista todas as propriedades do produtor autenticado.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<PropertySummaryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var ownerId = User.GetUserId();
        var result = await _mediator.Send(new GetPropertiesByOwnerQuery(ownerId), ct);
        return Ok(ApiResponse<IReadOnlyList<PropertySummaryDto>>.Ok(result));
    }

    /// <summary>
    /// Obtém uma propriedade com seus talhões.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PropertyDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var ownerId = User.GetUserId();
        var result = await _mediator.Send(new GetPropertyByIdQuery(id, ownerId), ct);
        return Ok(ApiResponse<PropertyDto>.Ok(result));
    }

    /// <summary>
    /// Cadastra uma nova propriedade rural.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PropertyDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePropertyRequest request, CancellationToken ct)
    {
        var ownerId = User.GetUserId();
        var command = new CreatePropertyCommand(request.Name, request.Location, request.TotalAreaHectares, ownerId);
        var result = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponse<PropertyDto>.Ok(result, "Propriedade cadastrada com sucesso."));
    }

    /// <summary>
    /// Atualiza uma propriedade existente.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PropertyDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePropertyRequest request, CancellationToken ct)
    {
        var ownerId = User.GetUserId();
        var command = new UpdatePropertyCommand(id, request.Name, request.Location, request.TotalAreaHectares, ownerId);
        var result = await _mediator.Send(command, ct);
        return Ok(ApiResponse<PropertyDto>.Ok(result, "Propriedade atualizada com sucesso."));
    }

    /// <summary>
    /// Remove (desativa) uma propriedade.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var ownerId = User.GetUserId();
        await _mediator.Send(new DeletePropertyCommand(id, ownerId), ct);
        return Ok(ApiResponse.Ok("Propriedade removida com sucesso."));
    }

    /// <summary>
    /// Adiciona um talhão a uma propriedade.
    /// </summary>
    [HttpPost("{propertyId:guid}/plots")]
    [ProducesResponseType(typeof(ApiResponse<PlotDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> AddPlot(Guid propertyId, [FromBody] AddPlotRequest request, CancellationToken ct)
    {
        var ownerId = User.GetUserId();
        var command = new AddPlotCommand(propertyId, request.Name, request.CropType, request.AreaHectares, ownerId);
        var result = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = propertyId },
            ApiResponse<PlotDto>.Ok(result, "Talhão adicionado com sucesso."));
    }

    /// <summary>
    /// Atualiza um talhão existente.
    /// </summary>
    [HttpPut("{propertyId:guid}/plots/{plotId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PlotDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdatePlot(Guid propertyId, Guid plotId, [FromBody] UpdatePlotRequest request, CancellationToken ct)
    {
        var ownerId = User.GetUserId();
        var command = new UpdatePlotCommand(propertyId, plotId, request.Name, request.CropType, request.AreaHectares, ownerId);
        var result = await _mediator.Send(command, ct);
        return Ok(ApiResponse<PlotDto>.Ok(result, "Talhão atualizado com sucesso."));
    }
}

public record CreatePropertyRequest(string Name, string Location, double TotalAreaHectares);
public record UpdatePropertyRequest(string Name, string Location, double TotalAreaHectares);
public record AddPlotRequest(string Name, string CropType, double AreaHectares);
public record UpdatePlotRequest(string Name, string CropType, double AreaHectares);
