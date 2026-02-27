using AgroSolutions.Common.Domain;

namespace AgroSolutions.Property.Domain.Entities;

public class Plot : Entity
{
    public Guid PropertyId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string CropType { get; private set; } = string.Empty;
    public double AreaHectares { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Plot() { }

    internal static Plot Create(Guid propertyId, string name, string cropType, double areaHectares)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Nome do talhão é obrigatório.");

        if (string.IsNullOrWhiteSpace(cropType))
            throw new DomainException("Tipo de cultura é obrigatório.");

        if (areaHectares <= 0)
            throw new DomainException("Área deve ser maior que zero.");

        return new Plot
        {
            PropertyId = propertyId,
            Name = name,
            CropType = cropType,
            AreaHectares = areaHectares
        };
    }

    public void Update(string name, string cropType, double areaHectares)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Nome do talhão é obrigatório.");

        if (string.IsNullOrWhiteSpace(cropType))
            throw new DomainException("Tipo de cultura é obrigatório.");

        if (areaHectares <= 0)
            throw new DomainException("Área deve ser maior que zero.");

        Name = name;
        CropType = cropType;
        AreaHectares = areaHectares;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
