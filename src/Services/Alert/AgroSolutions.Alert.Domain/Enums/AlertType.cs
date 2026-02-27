namespace AgroSolutions.Alert.Domain.Enums;

public enum AlertType
{
    DroughtWarning,
    ExtremeHeat,
    FloodRisk,
    PestRisk
}

public enum AlertSeverity
{
    Low,
    Medium,
    High,
    Critical
}

public enum AlertStatus
{
    Active,
    Acknowledged,
    Resolved
}
