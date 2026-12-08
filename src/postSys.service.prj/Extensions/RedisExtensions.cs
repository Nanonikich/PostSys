using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PostSys.Application.Options;
using StackExchange.Redis;

namespace PostSys.Service.Extensions;

/// <summary>Регистрация Redis.</summary>
public static class RedisExtensions
{
    /// <summary>Добавляет Redis и <see cref="IConnectionMultiplexer"/>.</summary>
    /// <param name="services">Сервисы.</param>
    /// <param name="configuration">Конфигурация.</param>
    /// <returns>Коллекция зарегистрированных сервисов.</returns>
    public static IServiceCollection AddPostSysRedis(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var redis = GetRedisOptions(configuration);
        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));

        if (!IsRedisEnabled(redis))
            return services;

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redis.Connection));
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redis.Connection;
            options.InstanceName = "postsys:";
        });

        return services;
    }

    /// <summary>Проверяет включен ли Redis и задана ли строка подключения.</summary>
    /// <param name="configuration">Конфигурация.</param>
    /// <returns>True, если Redis включен и задана ли строка подключения.</returns>
    public static bool IsRedisEnabled(this IConfiguration configuration)
        => IsRedisEnabled(GetRedisOptions(configuration));

    /// <summary>Предоставляет строку подключения Redis.</summary>
    /// <param name="configuration">Конфигурация.</param>
    /// <returns>Строка подключения Redis.</returns>
    public static string? GetRedisConnectionOrNull(this IConfiguration configuration)
    {
        var redis = GetRedisOptions(configuration);
        return IsRedisEnabled(redis) ? redis.Connection : null;
    }

    private static RedisOptions GetRedisOptions(IConfiguration configuration)
        => configuration.GetSection(RedisOptions.SectionName).Get<RedisOptions>() ?? new();

    private static bool IsRedisEnabled(RedisOptions redis)
        => redis.Enabled && !string.IsNullOrWhiteSpace(redis.Connection);
}