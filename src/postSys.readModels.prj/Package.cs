using System;
using HotChocolate;
using PostSys.Common.Data;
using PostSys.ReadModels.Contracts;
using PostSys.ReadModels.Helpers;

namespace PostSys.ReadModels;

/// <summary>Модель, описывающая посылку.</summary>
public class Package : ISoftDelete
{
    /// <summary>Идентификатор посылки.</summary>
    public Guid Id { get; init; }

    /// <summary>Габариты и вес.</summary>
    public Dimensions Dimensions { get; init; } = null!;

    /// <summary>Адрес доставки.</summary>
    public Address Address { get; init; } = null!;

    /// <summary>Статус жизненного цикла.</summary>
    public PackageStatus Status { get; init; }

    /// <summary>Идентификатор клиента-отправителя.</summary>
    public Guid PackageClientId { get; init; }

    /// <summary>Идентификатор клиента-получателя.</summary>
    public Guid RecipientClientId { get; init; }

    /// <summary>Идентификатор назначенного почтальона.</summary>
    public Guid? PackagePostmanId { get; init; }

    /// <inheritdoc/>
    [GraphQLIgnore]
    public bool IsDeleted { get; init; }
}