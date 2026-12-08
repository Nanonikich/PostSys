namespace PostSys.Domain.Packages.Checkers;

/// <summary>Проверки инвариантов посылки относительно связанных сущностей.</summary>
public interface IPackageParametersChecker
{
    /// <summary>Проверяет существование клиента (отправителя или получателя).</summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="cancellationToken"><see cref="CancellationToken"/>.</param>
    /// <returns><c>true</c> если клиент найден, иначе <c>false</c>.</returns>
    Task<bool> CheckExistenceOfClientAsync(Guid clientId, CancellationToken cancellationToken = default);

    /// <summary>Проверяет существование почтальона.</summary>
    /// <param name="postmanId">Идентификатор почтальона.</param>
    /// <param name="cancellationToken"><see cref="CancellationToken"/>.</param>
    /// <returns><c>true</c> если почтальон найден, иначе <c>false</c>.</returns>
    Task<bool> CheckExistenceOfPostmanAsync(Guid postmanId, CancellationToken cancellationToken = default);
}