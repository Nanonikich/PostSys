using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace PostSys.ReadModels.Contracts;

/// <summary>Модель сообщения, отправляемого подписчикам, об изменении параметра сущности.</summary>
[DataContract]
public class EntityParameterChangeMessageModel
{
    /// <summary>Сущность, над которой была выполнена операция.</summary>
    [JsonPropertyName("entity")]
    public string Entity { get; }

    /// <summary>Действие, выполненное над сущностью.</summary>
    [JsonPropertyName("action")]
    public string Action { get; }

    /// <summary>Идентификатор сущности.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; }

    /// <summary>Новое значение параметра сущности.</summary>
    [JsonPropertyName("value")]
    public string Value { get; }

    /// <summary>Создаёт экземпляр класса <see cref="EntityParameterChangeMessageModel"/>.</summary>
    /// <param name="entity">Сущность, над которой была выполнена операция.</param>
    /// <param name="action">Действие, выполненное над сущностью.</param>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="value">Новое значение параметра сущности.</param>
    public EntityParameterChangeMessageModel(string entity, string action, Guid id, string value)
    {
        Entity = entity;
        Action = action;
        Id = id;
        Value = value;
    }
}