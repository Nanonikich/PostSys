using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HotChocolate;
using HotChocolate.Data;
using HotChocolate.Types;
using PostSys.Application.Abstractions.Queries;
using PostSys.ReadModels;

namespace PostSys.Service.Api.Postmen;

/// <summary>Определяет запросы GraphQL для почтальонов.</summary>
[QueryType]
public static class Queries
{
    /// <summary>Возвращает почтальона по идентификатору.</summary>
    /// <param name="id">Идентификатор.</param>
    /// <param name="queries"><see cref="IPostmanQueries"/>.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Почтальон, если он существует.</returns>
    public static Task<Postman?> GetPostmanByIdAsync(
        Guid id,
        [Service] IPostmanQueries queries,
        CancellationToken cancellationToken)
    {
        return queries.GetByIdAsync(id, cancellationToken);
    }

    /// <summary>Возвращает всех почтальонов.</summary>
    /// <param name="queries"><see cref="IPostmanQueries"/>.</param>
    /// <returns>Все почтальоны.</returns>
    [UseOffsetPaging]
    [UseFiltering]
    [UseSorting]
    public static IQueryable<Postman> GetPostmen([Service] IPostmanQueries queries)
    {
        return queries.Query();
    }

    /// <summary>Авторизует почтальона по email и паролю.</summary>
    public static Task<Guid?> AuthorizePostmanAsync(
        string email,
        string password,
        [Service] IPostmanQueries queries,
        CancellationToken cancellationToken)
    {
        return queries.AuthenticateAsync(email, password, cancellationToken);
    }
}