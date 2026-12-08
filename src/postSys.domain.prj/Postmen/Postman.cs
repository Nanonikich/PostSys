using PostSys.Common.Data;
using PostSys.Domain.Abstractions;
using PostSys.Domain.Events;
using PostSys.Domain.Postmen.Checkers;
using PostSys.Domain.ValueObjects;

namespace PostSys.Domain.Postmen;

/// <summary>Агрегат почтальона</summary>
public class Postman : AggregateRoot, ISoftDelete
{
    #region Properties

    /// <summary>ФИО почтальона.</summary>
    public Fullname Fullname { get; private set; } = null!;

    /// <summary>
    /// Идентификатор текущей посылки в работе.
    /// <see cref="Guid.Empty"/> — нет активной доставки.
    /// </summary>
    public Guid PostmanPackageId { get; private set; }

    /// <summary>Email для входа в систему.</summary>
    public Email Email { get; private set; } = null!;

    /// <summary>Хеш пароля.</summary>
    public PasswordHash Password { get; private set; } = null!;

    /// <inheritdoc/>
    public bool IsDeleted { get; private set; }

    #endregion

    private Postman() { }

    private Postman(
        Fullname fullname,
        Guid postmanPackageId,
        Email email,
        PasswordHash password)
    {
        Id = Guid.NewGuid();
        Fullname = fullname ?? throw new ArgumentNullException(nameof(fullname));
        PostmanPackageId = postmanPackageId;
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Password = password ?? throw new ArgumentNullException(nameof(password));
    }

    #region Methods

    /// <summary>Создаёт нового почтальона (пользователя системы).</summary>
    /// <param name="fullname">ФИО.</param>
    /// <param name="packageId">Текущая посылка или <see cref="Guid.Empty"/>.</param>
    /// <param name="email">Email.</param>
    /// <param name="password">Хеш пароля.</param>
    /// <param name="checker">Проверки уникальности email и доступности посылки.</param>
    public static async Task<Postman> CreateAsync(
        Fullname fullname,
        Guid packageId,
        Email email,
        PasswordHash password,
        IPostmanParametersChecker checker)
    {
        ArgumentNullException.ThrowIfNull(checker);

        if (packageId != Guid.Empty && !await checker.CheckExistenceOfPackageAsync(packageId))
            throw new ArgumentException("Package does not exist!");

        if (packageId != Guid.Empty && !await checker.CheckPackageIsNotInOperationAsync(packageId))
            throw new ArgumentException("Package is in the work of another postman!");

        if (!await checker.CheckUniqueEmailAsync(email.Value))
            throw new ArgumentException("Email must be unique!");

        var postman = new Postman(fullname, packageId, email, password);
        postman.Raise(new PostmanCreated(postman.Id));
        return postman;
    }

    /// <summary>Назначает (или снимает) текущую посылку в работе.</summary>
    /// <param name="newPackageId">Идентификатор новой посылки.</param>
    /// <param name="checker"><see cref="IPostmanParametersChecker"/>.</param>
    public async Task ChangeAsync(Guid newPackageId, IPostmanParametersChecker checker)
    {
        ArgumentNullException.ThrowIfNull(checker);

        if (newPackageId != Guid.Empty && !await checker.CheckExistenceOfPackageAsync(newPackageId))
            throw new ArgumentException("Package does not exist!");

        if (newPackageId != Guid.Empty &&
            newPackageId != PostmanPackageId &&
            !await checker.CheckPackageIsNotInOperationAsync(newPackageId))
            throw new ArgumentException("Package is in the work of another postman!");

        PostmanPackageId = newPackageId;
        Raise(new PostmanPackageChanged(Id, newPackageId));
    }

    /// <summary>Снимает текущую посылку.</summary>
    public void ClearCurrentPackage()
    {
        if (PostmanPackageId == Guid.Empty)
            return;

        PostmanPackageId = Guid.Empty;
        Raise(new PostmanPackageChanged(Id, Guid.Empty));
    }

    /// <summary>Изменяет ФИО.</summary>
    /// <param name="newFullname">Новые ФИО.</param>
    public void ChangeFullname(Fullname newFullname)
    {
        Fullname = newFullname ?? throw new ArgumentNullException(nameof(newFullname));
        Raise(new PostmanFullnameChanged(Id, Fullname));
    }

    /// <summary>Изменяет email.</summary>
    /// <param name="newEmail">Новый email.</param>
    /// <param name="checker"><see cref="IPostmanParametersChecker"/>.</param>
    public async Task ChangeEmailAsync(Email newEmail, IPostmanParametersChecker checker)
    {
        ArgumentNullException.ThrowIfNull(newEmail);
        ArgumentNullException.ThrowIfNull(checker);

        if (!await checker.CheckUniqueEmailAsync(newEmail.Value))
            throw new ArgumentException("Email must be unique!");

        Email = newEmail;
        Raise(new PostmanEmailChanged(Id, Email.Value));
    }

    /// <summary>Изменяет пароль.</summary>
    /// <param name="newPassword">Новый пароль.</param>
    public void ChangePassword(PasswordHash newPassword)
    {
        Password = newPassword ?? throw new ArgumentNullException(nameof(newPassword));
        Raise(new PostmanPasswordChanged(Id));
    }

    #region ISoftDelete

    /// <summary>Удаляет почтальона (soft delete).</summary>
    public bool Delete()
    {
        if (IsDeleted)
            return false;

        IsDeleted = true;
        Raise(new PostmanDeleted(Id));
        return true;
    }

    #endregion

    #endregion
}