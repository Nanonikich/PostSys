using System;
using HotChocolate;
using PostSys.Common.Data;
using PostSys.ReadModels.Helpers;

namespace PostSys.ReadModels;

/// <summary>Модель, описывающая клиента.</summary>
public class Client : ISoftDelete
{
    /// <summary>Идентификатор клиента.</summary>
    public Guid Id { get; init; }

    /// <summary>Данные об имени клиента.</summary>
    public Fullname Fullname { get; init; } = null!;

    /// <summary>Номер телефона клиента.</summary>
    public string PhoneNumber { get; init; } = null!;

    /// <inheritdoc/>
    [GraphQLIgnore]
    public bool IsDeleted { get; init; }
}