namespace PostSys.Application.Options;

/// <summary>Настройки Keycloak.</summary>
public sealed class KeycloakOptions
{
    public const string SectionName = "Keycloak";

    public string Authority { get; set; } = string.Empty;

    public string? MetadataAddress { get; set; }

    public string Audience { get; set; } = "account";

    public string? ValidIssuer { get; set; }

    public bool RequireHttpsMetadata { get; set; }
}

/// <summary>Настройки Redis.</summary>
public sealed class RedisOptions
{
    public const string SectionName = "Redis";

    public bool Enabled { get; set; }

    public string Connection { get; set; } = "localhost:6379";
}

/// <summary>Настройки Kafka/Redpanda.</summary>
public sealed class KafkaOptions
{
    public const string SectionName = "Kafka";

    public bool Enabled { get; set; }

    public string BootstrapServers { get; set; } = "localhost:9092";

    public string DomainEventsTopic { get; set; } = "postsys.domain-events";
}