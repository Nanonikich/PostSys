using PostSys.Common.Data;
using PostSys.Domain.Abstractions;
using PostSys.Domain.Events;
using PostSys.Domain.Postmen.Checkers;
using PostSys.Domain.ValueObjects;

namespace PostSys.Domain.Postmen;

/// <summary>Агрегат почтальона.</summary>
public class Postman : AggregateRoot, ISoftDelete
{
    #region Properties

    /// <summary>Возвращает или задаёт данные об имени почтальона.</summary>
    /// <value>Данные об имени почтальона.</value>
    public Fullname Fullname { get; private set; } = null!;

    /// <summary>Возвращает или задаёт идентификатор посылки.</summary>
    /// <value>Идентификатор посылки.</value>
    public Guid PostmanPackageId { get; private set; }

    /// <summary>Возвращает или задаёт email почтальона для доступа в систему.</summary>
    /// <value>Email почтальона для доступа в систему.</value>
    public Email Email { get; private set; } = null!;

    /// <summary>Возвращает или задаёт хеш пароля.</summary>
    /// <value>Хеш пароля.</value>
    public PasswordHash Password { get; private set; } = null!;

    /// <summary>Возвращает или задаёт флаг удаления почтальона.</summary>
    /// <value>Флаг удаления почтальона.</value>
    public bool IsDeleted { get; private set; }

    #endregion

    /// <summary>Конструктор по умолчанию.</summary>
    private Postman() { }

    /// <summary>Создаёт экземпляр класса <see cref="Postman"/>.</summary>
    /// <param name="fullname">Данные об имени почтальона.</param>
    /// <param name="postmanPackageId">Идентификатор посылки.</param>
    /// <param name="email">Email почтальона для доступа в систему.</param>
    /// <param name="password">Пароль почтальона для доступа в систему.</param>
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

    /// <summary>Создаёт новою посылку с указанными данными.</summary>
    /// <param name="fullname">Данные об имени почтальона.</param>
    /// <param name="packageId">Идентификатор посылки.</param>
    /// <param name="email">Email почтальона для доступа в систему.</param>
    /// <param name="password">Пароль почтальона для доступа в систему.</param>
    /// <param name="checker"><see cref="IPostmanParametersChecker"/>.</param>
    public static async Task<Postman> CreateAsync(
        Fullname fullname,
        Guid packageId,
        Email email,
        PasswordHash password,
        IPostmanParametersChecker checker)
    {
        if(packageId != Guid.Empty && !await checker.CheckExistenceOfPackageAsync(packageId))
            throw new ArgumentException("Package does not exist!");

        if(!await checker.CheckPackageIsNotInOperationAsync(packageId))
            throw new ArgumentException("Package is in the work of another postman!");

        if (!await checker.CheckUniqueEmailAsync(email.Value))
            throw new ArgumentException("Email must be unique!");

        var postman = new Postman(fullname, packageId, email, password);
        postman.Raise(new PostmanCreated(postman.Id));
        return postman;
    }

    /// <summary>Изменяет данные почтальона.</summary>
    /// <param name="newPackageId">Новый идентификатор посылки.</param>
    /// <param name="checker"><see cref="IPostmanParametersChecker"/>.</param>
    public async Task ChangeAsync(Guid newPackageId, IPostmanParametersChecker checker)
    {
        if(newPackageId != Guid.Empty && !await checker.CheckExistenceOfPackageAsync(newPackageId))
            throw new ArgumentException("Package does not exist!");

        if(!await checker.CheckPackageIsNotInOperationAsync(newPackageId))
            throw new ArgumentException("Package is in the work of another postman!");

        PostmanPackageId = newPackageId;
        Raise(new PostmanPackageChanged(Id, newPackageId));
    }

    /// <summary>Изменяет имя почтальона.</summary>
    /// <param name="newFullname">Новые данные об имени почтальона.</param>
    public void ChangeFullname(Fullname newFullname)
    {
        Fullname = newFullname ?? throw new ArgumentNullException(nameof(newFullname));
        Raise(new PostmanFullnameChanged(Id, Fullname));
    }

    /// <summary>Изменяет Email почтальона.</summary>
    /// <param name="newEmail">Новый Email.</param>
    /// <param name="checker"><see cref="IPostmanParametersChecker"/>.</param>
    public async Task ChangeEmailAsync(Email newEmail, IPostmanParametersChecker checker)
    {
        ArgumentNullException.ThrowIfNull(newEmail);

        if (!await checker.CheckUniqueEmailAsync(newEmail.Value))
            throw new ArgumentException("Email must be unique!");

        Email = newEmail;
        Raise(new PostmanEmailChanged(Id, Email.Value));
    }

    /// <summary>Изменяет пароль почтальона.</summary>
    /// <param name="newPassword">Новый пароль почтальона.</param>
    public void ChangePassword(PasswordHash newPassword)
    {
        Password = newPassword ?? throw new ArgumentNullException(nameof(newPassword));
        Raise(new PostmanPasswordChanged(Id));
    }

    #region ISoftDelete

    /// <summary>Удаляет почтальона (soft delete).</summary>
    /// <returns>Удалось ли выполнить операцию удаления.</returns>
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