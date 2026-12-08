using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PostSys.Application.Abstractions;
using PostSys.Application.Options;
using PostSys.Dal.Messaging;

namespace PostSys.Service.Extensions;

/// <summary>Регистрация Kafka.</summary>
public static class KafkaExtensions
{
    /// <summary>Регистрирует <see cref="IDomainEventBus"/>.</summary>
    /// <param name="services">Сервисы.</param>
    /// <param name="configuration">Конфигурация.</param>
    /// <returns>Коллекция зарегистрированных сервисов.</returns>
    public static IServiceCollection AddPostSysKafka(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var kafka = configuration.GetSection(KafkaOptions.SectionName).Get<KafkaOptions>()  ?? new KafkaOptions();

        services.Configure<KafkaOptions>(configuration.GetSection(KafkaOptions.SectionName));

        if (kafka.Enabled && !string.IsNullOrWhiteSpace(kafka.BootstrapServers))
            services.AddSingleton<IDomainEventBus, KafkaDomainEventBus>();
        else
            services.AddSingleton<IDomainEventBus, NoOpDomainEventBus>();

        return services;
    }
}