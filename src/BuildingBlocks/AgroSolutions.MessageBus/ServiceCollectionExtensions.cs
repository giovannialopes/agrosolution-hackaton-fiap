using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AgroSolutions.MessageBus;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRabbitMqPublisher(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RabbitMqSettings>(opt =>
        {
            var section = configuration.GetSection(RabbitMqSettings.SectionName);
            opt.Host = section.GetValue<string>("Host") ?? opt.Host;
            opt.Port = section.GetValue<int?>("Port") ?? opt.Port;
            opt.Username = section.GetValue<string>("Username") ?? opt.Username;
            opt.Password = section.GetValue<string>("Password") ?? opt.Password;
            opt.VirtualHost = section.GetValue<string>("VirtualHost") ?? opt.VirtualHost;
            opt.ExchangeName = section.GetValue<string>("ExchangeName") ?? opt.ExchangeName;
        });
        services.AddSingleton<IEventPublisher, RabbitMqPublisher>();
        return services;
    }

    public static IServiceCollection AddRabbitMqConsumer<TEvent, THandler>(
        this IServiceCollection services,
        IConfiguration configuration,
        string queueName,
        string routingKey)
        where TEvent : IntegrationEvent
        where THandler : class, IEventConsumer<TEvent>
    {
        services.Configure<RabbitMqSettings>(opt =>
        {
            var section = configuration.GetSection(RabbitMqSettings.SectionName);
            opt.Host = section.GetValue<string>("Host") ?? opt.Host;
            opt.Port = section.GetValue<int?>("Port") ?? opt.Port;
            opt.Username = section.GetValue<string>("Username") ?? opt.Username;
            opt.Password = section.GetValue<string>("Password") ?? opt.Password;
            opt.VirtualHost = section.GetValue<string>("VirtualHost") ?? opt.VirtualHost;
            opt.ExchangeName = section.GetValue<string>("ExchangeName") ?? opt.ExchangeName;
        });
        services.AddScoped<IEventConsumer<TEvent>, THandler>();

        services.AddHostedService(sp =>
            new RabbitMqConsumerBackgroundService<TEvent>(
                sp,
                sp.GetRequiredService<IOptions<RabbitMqSettings>>(),
                queueName,
                routingKey,
                sp.GetRequiredService<ILogger<RabbitMqConsumerBackgroundService<TEvent>>>()));

        return services;
    }
}
