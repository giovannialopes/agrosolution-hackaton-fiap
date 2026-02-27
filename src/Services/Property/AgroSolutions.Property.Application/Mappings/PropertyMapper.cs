using AgroSolutions.Property.Application.DTOs;
using AgroSolutions.Property.Domain.Entities;

namespace AgroSolutions.Property.Application.Mappings;

public static class PropertyMapper
{
    public static PropertyDto ToDto(this RuralProperty property) => new(
        property.Id,
        property.Name,
        property.Location,
        property.TotalAreaHectares,
        property.OwnerId,
        property.IsActive,
        property.CreatedAt,
        property.Plots.Select(p => p.ToDto()).ToList()
    );

    public static PlotDto ToDto(this Plot plot) => new(
        plot.Id,
        plot.PropertyId,
        plot.Name,
        plot.CropType,
        plot.AreaHectares,
        plot.IsActive,
        plot.CreatedAt
    );

    public static PropertySummaryDto ToSummaryDto(this RuralProperty property) => new(
        property.Id,
        property.Name,
        property.Location,
        property.TotalAreaHectares,
        property.Plots.Count(p => p.IsActive),
        property.CreatedAt
    );
}
