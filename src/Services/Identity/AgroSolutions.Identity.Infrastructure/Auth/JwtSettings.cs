namespace AgroSolutions.Identity.Infrastructure.Auth;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "AgroSolutions";
    public string Audience { get; set; } = "AgroSolutions";
    public int ExpirationInMinutes { get; set; } = 60;
}
