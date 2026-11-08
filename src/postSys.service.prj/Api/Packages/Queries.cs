using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HotChocolate;
using HotChocolate.Data;
using HotChocolate.Types;
using PostSys.Application.Abstractions.Queries;
using PostSys.ReadModels;

namespace PostSys.Service.Api.Packages;

/// <summary>Определяет запросы GraphQL для посылок.</summary>
[QueryType]
public static class Queries
{
    /// <summary>Возвращает посылку по идентификатору.</summary>
    /// <param name="id">Идентификатор.</param>
    /// <param name="queries"><see cref="IPackageQueries"/>.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Посылка, если она существует.</returns>
    public static Task<Package?> GetPackageByIdAsync(
        Guid id,
        [Service] IPackageQueries queries,
        CancellationToken cancellationToken)
    {
        return queries.GetByIdAsync(id, cancellationToken);
    }

    /// <summary>Возвращает все посылки.</summary>
    /// <param name="queries"><see cref="IPackageQueries"/>.</param>
    /// <returns>Все посылки.</returns>
    [UseOffsetPaging]
    [UseFiltering]
    [UseSorting]
    public static IQueryable<Package> GetPackages([Service] IPackageQueries queries)
    {
        return queries.Query();
    }
}