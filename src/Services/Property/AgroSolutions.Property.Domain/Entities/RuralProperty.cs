using AgroSolutions.Common.Domain;

namespace AgroSolutions.Property.Domain.Entities;

public class RuralProperty : Entity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public double TotalAreaHectares { get; private set; }
    public Guid OwnerId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private readonly List<Plot> _plots = new();
    public IReadOnlyCollection<Plot> Plots => _plots.AsReadOnly();

    private RuralProperty() { }

    public static RuralProperty Create(string name, string location, double totalAreaHectares, Guid ownerId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Nome da propriedade é obrigatório.");

        if (string.IsNullOrWhiteSpace(location))
            throw new DomainException("Localização é obrigatória.");

        if (totalAreaHectares <= 0)
            throw new DomainException("Área total deve ser maior que zero.");

        if (ownerId == Guid.Empty)
            throw new DomainException("Proprietário é obrigatório.");

        return new RuralProperty
        {
            Name = name,
            Location = location,
            TotalAreaHectares = totalAreaHectares,
            OwnerId = ownerId
        };
    }

    public void Update(string name, string location, double totalAreaHectares)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Nome da propriedade é obrigatório.");

        if (string.IsNullOrWhiteSpace(location))
            throw new DomainException("Localização é obrigatória.");

        if (totalAreaHectares <= 0)
            throw new DomainException("Área total deve ser maior que zero.");

        Name = name;
        Location = location;
        TotalAreaHectares = totalAreaHectares;
        UpdatedAt = DateTime.UtcNow;
    }

    public Plot AddPlot(string name, string cropType, double areaHectares)
    {
        var totalPlotArea = _plots.Where(p => p.IsActive).Sum(p => p.AreaHectares) + areaHectares;
        if (totalPlotArea > TotalAreaHectares)
            throw new DomainException(
                $"Área dos talhões ({totalPlotArea:F2} ha) excede a área total da propriedade ({TotalAreaHectares:F2} ha).");

        var plot = Plot.Create(Id, name, cropType, areaHectares);
        _plots.Add(plot);
        UpdatedAt = DateTime.UtcNow;
        return plot;
    }

    public void RemovePlot(Guid plotId)
    {
        var plot = _plots.FirstOrDefault(p => p.Id == plotId)
            ?? throw new NotFoundException("Talhão", plotId);

        plot.Deactivate();
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        foreach (var plot in _plots)
            plot.Deactivate();
        UpdatedAt = DateTime.UtcNow;
    }
}
