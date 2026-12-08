using System.Threading;
using System.Threading.Tasks;
using PostSys.Application.Abstractions;
using PostSys.Domain.Abstractions;

namespace PostSys.Dal.Messaging;

/// <summary>Заглушка шины событий, когда Kafka отключена.</summary>
public sealed class NoOpDomainEventBus : IDomainEventBus
{
    /// <inheritdoc/>
    public Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}