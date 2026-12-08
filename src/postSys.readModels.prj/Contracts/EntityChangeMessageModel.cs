using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace PostSys.ReadModels.Contracts;

/// <summary>Модель сообщения, отправляемого подписчикам, об изменении сущности.</summary>
[DataContract]
public class EntityChangeMessageModel
{
    /// <summary>Сущность, над которой была выполнена операция.</summary>
    [JsonPropertyName("entity")]
    public string Entity { get; }

    /// <summary>Идентификатор сущности.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; }

    /// <summary>Создаёт экземпляр класса <see cref="EntityChangeMessageModel"/>.</summary>
    /// <param name="entity">Сущность, над которой была выполнена операция.</param>
    /// <param name="id">Идентификатор сущности.</param>
    public EntityChangeMessageModel(string entity, Guid id)
    {
        Entity = entity;
        Id = id;
    }
}