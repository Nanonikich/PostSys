using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PostSys.Application.Abstractions;
using PostSys.Application.Options;
using PostSys.Domain.Abstractions;

namespace PostSys.Dal.Messaging;

/// <summary>Публикация доменных событий в Kafka/Redpanda.</summary>
public sealed class KafkaDomainEventBus : IDomainEventBus, IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IProducer<string, string> _producer;
    private readonly KafkaOptions _options;
    private readonly ILogger<KafkaDomainEventBus> _logger;

    public KafkaDomainEventBus(IOptions<KafkaOptions> options, ILogger<KafkaDomainEventBus> logger)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        var config = new ProducerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            Acks = Acks.Leader,
            MessageTimeoutMs = 5000
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    /// <inheritdoc/>
    public async Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        if (!_options.Enabled)
            return;

        var eventType = domainEvent.GetType().Name;
        var envelope = new
        {
            eventType,
            occurredAt = DateTimeOffset.UtcNow,
            payload = domainEvent
        };

        try
        {
            var message = new Message<string, string>
            {
                Key = eventType,
                Value = JsonSerializer.Serialize(envelope, JsonOptions)
            };

            var result = await _producer.ProduceAsync(_options.DomainEventsTopic, message, cancellationToken);
            _logger.LogDebug(
                "Published domain event {EventType} to {Topic} @ {Offset}",
                eventType,
                result.Topic,
                result.Offset);
        }
        catch (Exception ex)
        {
            // Не откатываем уже закоммиченную UoW-транзакцию
            _logger.LogError(ex, "Failed to publish domain event {EventType} to Kafka", eventType);
        }
    }

    /// <inheritdoc/>
    public void Dispose() => _producer.Dispose();
}