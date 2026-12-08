using System;
using HotChocolate;
using PostSys.Common.Data;
using PostSys.ReadModels.Helpers;

namespace PostSys.ReadModels;

/// <summary>Модель, описывающая почтальона.</summary>
public class Postman : ISoftDelete
{
    /// <summary>Идентификатор почтальона.</summary>
    public Guid Id { get; init; }

    /// <summary>ФИО.</summary>
    public Fullname Fullname { get; init; } = null!;

    /// <summary>Идентификатор текущей посылки в работе.</summary>
    public Guid PostmanPackageId { get; init; }

    /// <summary>Email для входа.</summary>
    public string Email { get; init; } = null!;

    /// <summary>Хеш пароля.</summary>
    [GraphQLIgnore]
    public string Password { get; init; } = null!;

    /// <inheritdoc/>
    [GraphQLIgnore]
    public bool IsDeleted { get; init; }
}