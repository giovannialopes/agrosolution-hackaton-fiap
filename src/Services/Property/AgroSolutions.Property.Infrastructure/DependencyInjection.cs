using System.Text;
using AgroSolutions.Property.Domain.Repositories;
using AgroSolutions.Property.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace AgroSolutions.Property.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPropertyInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PropertyDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("PropertyDb")));

        services.AddScoped<IRuralPropertyRepository, RuralPropertyRepository>();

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
