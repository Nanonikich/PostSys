using PostSys.Domain.Abstractions;

namespace PostSys.Application.Abstractions;

/// <summary>Шина публикации доменных событий во внешние брокеры.</summary>
public interface IDomainEventBus
{
    /// <summary>Публикует доменное событие. Ошибки не должны откатывать уже закоммиченную транзакцию.</summary>
    Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
}