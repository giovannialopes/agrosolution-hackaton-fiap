using AgroSolutions.Observability;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("ApiGateway");

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseObservability();
app.UseCors("AllowAll");
app.MapReverseProxy();
app.MapHealthChecks("/health");

Log.Information("API Gateway starting on port 8080...");
app.Run();
