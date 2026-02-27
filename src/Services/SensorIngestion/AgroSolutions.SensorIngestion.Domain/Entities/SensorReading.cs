using AgroSolutions.Common.Domain;

namespace AgroSolutions.SensorIngestion.Domain.Entities;

public class SensorReading : Entity, IAggregateRoot
{
    public Guid PlotId { get; private set; }
    public double SoilMoisture { get; private set; }
    public double Temperature { get; private set; }
    public double Precipitation { get; private set; }
    public DateTime ReadingTimestamp { get; private set; }

    private SensorReading() { }

    public static SensorReading Create(
        Guid plotId,
        double soilMoisture,
        double temperature,
        double precipitation,
        DateTime? readingTimestamp = null)
    {
        if (plotId == Guid.Empty)
            throw new DomainException("Talhão é obrigatório.");

        if (soilMoisture < 0 || soilMoisture > 100)
            throw new DomainException("Umidade do solo deve estar entre 0% e 100%.");

        if (temperature < -50 || temperature > 60)
            throw new DomainException("Temperatura deve estar entre -50°C e 60°C.");

        if (precipitation < 0)
            throw new DomainException("Precipitação não pode ser negativa.");

        return new SensorReading
        {
            PlotId = plotId,
            SoilMoisture = soilMoisture,
            Temperature = temperature,
            Precipitation = precipitation,
            ReadingTimestamp = readingTimestamp ?? DateTime.UtcNow
        };
    }
}
