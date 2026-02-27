using System.Text;
using AgroSolutions.Alert.Application.Services;
using AgroSolutions.Alert.Domain.Repositories;
using AgroSolutions.Alert.Domain.Rules;
using AgroSolutions.Alert.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace AgroSolutions.Alert.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAlertInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AlertDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("AlertDb")));

        services.AddScoped<IAlertRepository, AlertRepository>();
        services.AddScoped<ISensorSnapshotRepository, SensorSnapshotRepository>();

        services.AddScoped<IAlertRule, DroughtAlertRule>();
        services.AddScoped<IAlertRule, ExtremeHeatAlertRule>();
        services.AddScoped<IAlertRule, FloodRiskAlertRule>();

        services.AddScoped<AlertProcessor>();

        var jwtSecret = configuration["Jwt:Secret"]!;
        var jwtIssuer = configuration["Jwt:Issuer"] ?? "AgroSolutions";
        var jwtAudience = configuration["Jwt:Audience"] ?? "AgroSolutions";

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddAuthorization();

        return services;
    }
}
