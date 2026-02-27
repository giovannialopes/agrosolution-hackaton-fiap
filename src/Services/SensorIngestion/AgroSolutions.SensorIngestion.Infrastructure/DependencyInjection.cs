using System.Text;
using AgroSolutions.SensorIngestion.Domain.Repositories;
using AgroSolutions.SensorIngestion.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace AgroSolutions.SensorIngestion.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSensorInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SensorDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("SensorDb")));

        services.AddScoped<ISensorReadingRepository, SensorReadingRepository>();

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
