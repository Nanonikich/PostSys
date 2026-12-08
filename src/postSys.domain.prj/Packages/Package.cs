using PostSys.Common.Data;
using PostSys.Domain.Abstractions;
using PostSys.Domain.Events;
using PostSys.Domain.Packages.Checkers;
using PostSys.Domain.ValueObjects;

namespace PostSys.Domain.Packages;

/// <summary>Агрегат посылки</summary>
public class Package : AggregateRoot, ISoftDelete
{
    #region Properties

    /// <summary>Габариты и вес посылки.</summary>
    public Dimensions Dimensions { get; private set; } = null!;

    /// <summary>Адрес доставки.</summary>
    public Address Address { get; private set; } = null!;

    /// <summary>Статус жизненного цикла посылки.</summary>
    public PackageStatus Status { get; private set; } = null!;

    /// <summary>Идентификатор клиента-отправителя.</summary>
    public Guid PackageClientId { get; private set; }

    /// <summary>Идентификатор клиента-получателя.</summary>
    public Guid RecipientClientId { get; private set; }

    /// <summary>Идентификатор назначенного почтальона.</summary>
    public Guid? PackagePostmanId { get; private set; }

    /// <inheritdoc/>
    public bool IsDeleted { get; private set; }

    #endregion

    private Package() { }

    private Package(
        Dimensions dimensions,
        Address address,
        PackageStatus status,
        Guid senderClientId,
        Guid recipientClientId,
        Guid? packagePostmanId)
    {
        Id = Guid.NewGuid();
        Dimensions = dimensions ?? throw new ArgumentNullException(nameof(dimensions));
        Address = address ?? throw new ArgumentNullException(nameof(address));
        Status = status ?? throw new ArgumentNullException(nameof(status));
        PackageClientId = senderClientId;
        RecipientClientId = recipientClientId;
        PackagePostmanId = packagePostmanId;
    }

    #region Methods

    /// <summary>Создаёт посылку от отправителя к получателю.</summary>
    /// <param name="dimensions">Параметры посылки.</param>
    /// <param name="address">Адрес.</param>
    /// <param name="status">Статус.</param>
    /// <param name="senderClientId">Идентификатор клиента-отправителя.</param>
    /// <param name="recipientClientId">Идентификатор клиента-получателя.</param>
    /// <param name="packagePostmanId">Идентификатор почтальона.</param>
    /// <param name="checker"><see cref="IPackageParametersChecker"/>.</param>
    public static async Task<Package> CreateAsync(
        Dimensions dimensions,
        Address address,
        PackageStatus status,
        Guid senderClientId,
        Guid recipientClientId,
        Guid? packagePostmanId,
        IPackageParametersChecker checker)
    {
        ArgumentNullException.ThrowIfNull(checker);

        if (senderClientId == Guid.Empty)
            throw new ArgumentException("Sender client id is required.", nameof(senderClientId));
        if (recipientClientId == Guid.Empty)
            throw new ArgumentException("Recipient client id is required.", nameof(recipientClientId));
        if (senderClientId == recipientClientId)
            throw new ArgumentException("Sender and recipient must be different clients.");

        if (!await checker.CheckExistenceOfClientAsync(senderClientId))
            throw new ArgumentException("Sender client does not exist!");
        if (!await checker.CheckExistenceOfClientAsync(recipientClientId))
            throw new ArgumentException("Recipient client does not exist!");

        var normalizedPostmanId = NormalizePostmanId(packagePostmanId);

        if (normalizedPostmanId.HasValue &&
            !await checker.CheckExistenceOfPostmanAsync(normalizedPostmanId.Value))
            throw new ArgumentException("Postman does not exist!");

        if (!normalizedPostmanId.HasValue &&
            status.Value == Contracts.PackageStatus.InWork)
            throw new ArgumentException("Package in delivery must have an assigned postman.");

        var package = new Package(
            dimensions,
            address,
            status,
            senderClientId,
            recipientClientId,
            normalizedPostmanId);
        package.Raise(new PackageCreated(package.Id));
        return package;
    }

    /// <summary>Изменяет отправителя, получателя и/или назначенного почтальона.</summary>
    /// <param name="senderClientId">Идентификатор клиента-отправителя.</param>
    /// <param name="recipientClientId">Идентификатор клиента-получателя.</param>
    /// <param name="postmanId">Идентификатор почтальона.</param>
    /// <param name="checker"><see cref="IPackageParametersChecker"/>.</param>
    public async Task ChangeAsync(
        Guid senderClientId,
        Guid recipientClientId,
        Guid? postmanId,
        IPackageParametersChecker checker)
    {
        ArgumentNullException.ThrowIfNull(checker);

        if (senderClientId == Guid.Empty)
            throw new ArgumentException("Sender client id is required.", nameof(senderClientId));
        if (recipientClientId == Guid.Empty)
            throw new ArgumentException("Recipient client id is required.", nameof(recipientClientId));
        if (senderClientId == recipientClientId)
            throw new ArgumentException("Sender and recipient must be different clients.");

        if (!await checker.CheckExistenceOfClientAsync(senderClientId))
            throw new ArgumentException("Sender client does not exist!");
        if (!await checker.CheckExistenceOfClientAsync(recipientClientId))
            throw new ArgumentException("Recipient client does not exist!");

        var normalizedPostmanId = NormalizePostmanId(postmanId);

        if (normalizedPostmanId.HasValue && !await checker.CheckExistenceOfPostmanAsync(normalizedPostmanId.Value))
            throw new ArgumentException("Postman does not exist!");

        PackageClientId = senderClientId;
        RecipientClientId = recipientClientId;
        PackagePostmanId = normalizedPostmanId;
        Raise(new PackageAssignmentsChanged(
            Id,
            senderClientId,
            recipientClientId,
            normalizedPostmanId ?? Guid.Empty));
    }

    /// <summary>Назначает почтальона на посылку (без смены отправителя/получателя).</summary>
    /// <param name="postmanId">Идентификатор почтальона.</param>
    /// <param name="checker"><see cref="IPackageParametersChecker"/>.</param>
    public async Task AssignPostmanAsync(Guid postmanId, IPackageParametersChecker checker)
    {
        ArgumentNullException.ThrowIfNull(checker);

        if (postmanId == Guid.Empty)
            throw new ArgumentException("Postman id is required.", nameof(postmanId));
        if (!await checker.CheckExistenceOfPostmanAsync(postmanId))
            throw new ArgumentException("Postman does not exist!");

        PackagePostmanId = postmanId;
        Raise(new PackageAssignmentsChanged(Id, PackageClientId, RecipientClientId, postmanId));
    }

    /// <summary>Изменяет габариты посылки.</summary>
    /// <param name="newDimensions">Новые габариты посылки.</param>

    public void ChangeDimensions(Dimensions newDimensions)
    {
        Dimensions = newDimensions ?? throw new ArgumentNullException(nameof(newDimensions));
        Raise(new PackageDimensionsChanged(Id, Dimensions));
    }

    /// <summary>Изменяет адрес доставки.</summary>
    /// <param name="newAddress">Новый адрес доставки.</param>
    public void ChangeAddress(Address newAddress)
    {
        Address = newAddress ?? throw new ArgumentNullException(nameof(newAddress));
        Raise(new PackageAddressChanged(Id, Address));
    }

    /// <summary>Изменяет статус посылки.</summary>
    /// <param name="newStatus">Новый статус посылки.</param>
    public void ChangeStatus(PackageStatus newStatus)
    {
        ArgumentNullException.ThrowIfNull(newStatus);

        if (newStatus.Value is Contracts.PackageStatus.InWork or Contracts.PackageStatus.Delivered
            && !PackagePostmanId.HasValue)
            throw new InvalidOperationException("Cannot change status without an assigned postman.");

        Status = newStatus;
        Raise(new PackageStatusChanged(Id, Status));
    }

    private static Guid? NormalizePostmanId(Guid? postmanId)
        => postmanId is null || postmanId == Guid.Empty ? null : postmanId;

    #region ISoftDelete

    /// <summary>Удаляет посылку (soft delete).</summary>
    public bool Delete()
    {
        if (IsDeleted)
            return false;

        IsDeleted = true;
        Raise(new PackageDeleted(Id));
        return true;
    }

    #endregion

    #endregion
}