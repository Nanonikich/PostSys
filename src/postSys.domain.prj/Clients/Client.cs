using PostSys.Common.Data;
using PostSys.Domain.Abstractions;
using PostSys.Domain.Events;
using PostSys.Domain.ValueObjects;

namespace PostSys.Domain.Clients;

/// <summary>Агрегат клиента.</summary>
public class Client : AggregateRoot, ISoftDelete
{
    /// <summary>Возвращает или задаёт данные об имени клиента.</summary>
    /// <value>Данные об имени клиента.</value>
    public Fullname Fullname { get; private set; } = null!;

    /// <summary>Возвращает или задаёт номер телефона клиента.</summary>
    /// <value>Номер телефона клиента.</value>
    public PhoneNumber PhoneNumber { get; private set; } = null!;

    /// <summary>Возвращает или задаёт флаг удаления клиента.</summary>
    /// <value>Флаг удаления клиента.</value>
    public bool IsDeleted { get; private set; }

    /// <summary>Конструктор по умолчанию.</summary>
    private Client() { }

    /// <summary>Создаёт экземпляр класса <see cref="Client"/>.</summary>
    /// <param name="fullname">Данные об имени клиента.</param>
    /// <param name="phoneNumber">Номер телефона клиента.</param>
    private Client(Fullname fullname, PhoneNumber phoneNumber)
    {
        Id = Guid.NewGuid();
        Fullname = fullname ?? throw new ArgumentNullException(nameof(fullname));
        PhoneNumber = phoneNumber ?? throw new ArgumentNullException(nameof(phoneNumber));
    }

    /// <summary>Создаёт нового клиента с указанными данными.</summary>
    /// <param name="fullname">Данные об имени клиента.</param>
    /// <param name="phoneNumber">Номер телефона клиента.</param>
    public static Client Create(Fullname fullname, PhoneNumber phoneNumber)
    {
        var client = new Client(fullname, phoneNumber);
        client.Raise(new ClientCreated(client.Id));
        return client;
    }

    /// <summary>Изменяет имя клиента.</summary>
    /// <param name="newFullname">Новые данные об имени клиента.</param>
    public void ChangeFullname(Fullname newFullname)
    {
        Fullname = newFullname ?? throw new ArgumentNullException(nameof(newFullname));
        Raise(new ClientFullnameChanged(Id, Fullname));
    }

    /// <summary>Изменяет номер телефона клиента.</summary>
    /// <param name="newPhoneNumber">Новый номер телефона клиента.</param>
    public void ChangePhoneNumber(PhoneNumber newPhoneNumber)
    {
        PhoneNumber = newPhoneNumber ?? throw new ArgumentNullException(nameof(newPhoneNumber));
        Raise(new ClientPhoneNumberChanged(Id, PhoneNumber.Value));
    }

    #region ISoftDelete

    /// <summary>Удаляет клиента (soft delete).</summary>
    /// <returns>Удалось ли выполнить операцию удаления.</returns>
    public bool Delete()
    {
        if (IsDeleted)
            return false;

        IsDeleted = true;
        Raise(new ClientDeleted(Id));
        return true;
    }

    #endregion
}