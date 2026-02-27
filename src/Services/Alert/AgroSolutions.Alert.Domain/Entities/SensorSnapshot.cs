using AgroSolutions.Common.Domain;

namespace AgroSolutions.Alert.Domain.Entities;

/// <summary>
/// Cópia local dos dados de sensor recebidos via mensageria.
/// O Alert Service mantém seu próprio estado para avaliar regras temporais (ex: 24h).
/// </summary>
public class SensorSnapshot : Entity
{
    public Guid PlotId { get; private set; }
    public double SoilMoisture { get; private set; }
    public double Temperature { get; private set; }
    public double Precipitation { get; private set; }
    public DateTime ReadingTimestamp { get; private set; }

    private SensorSnapshot() { }

    public static SensorSnapshot Create(
        Guid plotId, double soilMoisture, double temperature, double precipitation, DateTime readingTimestamp)
    {
        return new SensorSnapshot
        {
            PlotId = plotId,
            SoilMoisture = soilMoisture,
            Temperature = temperature,
            Precipitation = precipitation,
            ReadingTimestamp = readingTimestamp
        };
    }
}
