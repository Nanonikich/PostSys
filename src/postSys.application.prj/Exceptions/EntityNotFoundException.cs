namespace PostSys.Application.Exceptions;

/// <summary>Представляет исключение, возникающее в случае, если заданная сущность не была найдена.</summary>
public sealed class EntityNotFoundException : Exception
{
    /// <summary>Текстовое представление идентификатора сущности.</summary>
    public string EntityId { get; }

    /// <summary>Тип сущности.</summary>
    public string EntityType { get; }

    /// <summary>Конструктор по умолчанию.</summary>
    public EntityNotFoundException() : base("Entity not found.")
    {
        EntityId = string.Empty;
        EntityType = string.Empty;
    }

    /// <summary>Создаёт экземпляр класса <see cref="EntityNotFoundException" />.</summary>
    /// <param name="entityType">Тип сущности.</param>
    /// <param name="entityId">Текстовое представление идентификатора сущности.</param>
    public EntityNotFoundException(string entityType, string entityId)
        : base(
            !string.IsNullOrWhiteSpace(entityId) || !string.IsNullOrWhiteSpace(entityType)
            ? string.IsNullOrWhiteSpace(entityType) ? "Entity not found."
            : string.IsNullOrWhiteSpace(entityId) ? "Entity with type not found."
            : "Entity with type and id not found." : "Entity not found.")
    {
        EntityType = entityType;
        EntityId = entityId;
    }

    /// <summary>Проверяет сущность на Null и если равна, создает исключение.</summary>
    /// <param name="entity">Проверяемая сущность.</param>
    /// <param name="entityType">Тип сущности.</param>
    /// <param name="entityId">Текстовое представление идентификатора сущности.</param>
    /// <exception cref="EntityNotFoundException">Если сущность равна Null.</exception>
    public static void ThrowIfNull(object? entity, string entityType, string entityId)
    {
        if(entity == null)
            throw new EntityNotFoundException(entityType, entityId);
    }
}