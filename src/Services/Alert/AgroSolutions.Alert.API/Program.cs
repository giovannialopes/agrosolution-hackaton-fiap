using AgroSolutions.Alert.Application.Consumers;
using AgroSolutions.Alert.Application.Queries.GetActiveAlerts;
using AgroSolutions.Alert.Infrastructure;
using AgroSolutions.Alert.Infrastructure.Persistence;
using AgroSolutions.Common.API;
using AgroSolutions.MessageBus;
using AgroSolutions.MessageBus.Events;
using AgroSolutions.Observability;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("AlertService");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AgroSolutions - Alert Service",
        Version = "v1",
        Description = "Serviço de alertas inteligentes para agricultura de precisão."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT: Bearer {seu_token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAlertInfrastructure(builder.Configuration);

builder.Services.AddRabbitMqConsumer<SensorDataReceivedEvent, SensorDataConsumer>(
    builder.Configuration,
    queueName: "alert-service.sensor-data",
    routingKey: "sensor.data.received");

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetActiveAlertsQuery).Assembly));

builder.Services.AddHealthChecks();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AlertDbContext>();
    await db.Database.MigrateAsync();
}

app.UseObservability();
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Alert Service v1"));

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

Log.Information("Alert Service starting on port 5004...");
app.Run();
