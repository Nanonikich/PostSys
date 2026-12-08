using System;
using ReactiveUI;
using PostSys.Gui.ViewModels;
using PostSys.ReadModels.Helpers;

namespace PostSys.Gui.Helpers;

/// <summary>Модель представления заказчика.</summary>
public sealed class ClientOfOrderHelper : ViewModelBase
{
    private Fullname _fullname;
    private string _phoneNumber;

    /// <summary>Идентификатор клиента.</summary>
    public Guid Id { get; init; }

    /// <summary>Данные об имени клиента.</summary>
    public Fullname Fullname
    {
        get => _fullname;
        set => this.RaiseAndSetIfChanged(ref _fullname, value);
    }

    /// <summary>Номер телефона клиента.</summary>
    public string PhoneNumber
    {
        get => _phoneNumber;
        set => this.RaiseAndSetIfChanged(ref _phoneNumber, value);
    }
}