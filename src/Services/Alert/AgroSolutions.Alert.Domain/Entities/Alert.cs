using AgroSolutions.Alert.Domain.Enums;
using AgroSolutions.Common.Domain;

namespace AgroSolutions.Alert.Domain.Entities;

public class Alert : Entity, IAggregateRoot
{
    public Guid PlotId { get; private set; }
    public AlertType Type { get; private set; }
    public AlertSeverity Severity { get; private set; }
    public AlertStatus Status { get; private set; } = AlertStatus.Active;
    public string Description { get; private set; } = string.Empty;
    public DateTime? ResolvedAt { get; private set; }

    private Alert() { }

    public static Alert Create(Guid plotId, AlertType type, AlertSeverity severity, string description)
    {
        if (plotId == Guid.Empty)
            throw new DomainException("Talhão é obrigatório para gerar alerta.");

        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Descrição do alerta é obrigatória.");

        return new Alert
        {
            PlotId = plotId,
            Type = type,
            Severity = severity,
            Description = description
        };
    }

    public void Acknowledge()
    {
        if (Status != AlertStatus.Active)
            throw new DomainException("Apenas alertas ativos podem ser reconhecidos.");

        Status = AlertStatus.Acknowledged;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Resolve()
    {
        if (Status == AlertStatus.Resolved)
            throw new DomainException("Alerta já está resolvido.");

        Status = AlertStatus.Resolved;
        ResolvedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}
