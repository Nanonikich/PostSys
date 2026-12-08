using System;
using System.Threading.Tasks;
using System.Windows.Input;
using NLog;
using ReactiveUI;
using PostSys.Client;
using PostSys.Client.Data;
using PostSys.Gui.Configuration;
using PostSys.Gui.Helpers;
using PostSys.ReadModels.Contracts;

namespace PostSys.Gui.ViewModels;

/// <summary>Модель представления описания посылки.</summary>
public class OrderDescriptionViewModel : ViewModelBase, IActivatableViewModel
{
    private static readonly ILogger Log = LogManager.GetCurrentClassLogger();

    public string _imagePath;
    public string _address;
    public ClientOfOrderHelper _clientInfo;
    private Guid _packageId;
    private PackageStatus _status;
    private readonly IPackageGraphQlClient _packageGraphQlClient;

    #region Properties

    #region Commands

    /// <summary>Команда кнопки выбора заказа.</summary>
    public ICommand SelectOrderCommand { get; }

    #endregion

    /// <inheritdoc/>
    public ViewModelActivator Activator { get; }

    /// <summary>Флаг выбранной почтальоном посылки.</summary>
    public bool IsCurrent { get; private set; }

    /// <summary>Идентификатор посылки.</summary>
    public Guid PackageId
    {
        get => _packageId;
        set => this.RaiseAndSetIfChanged(ref _packageId, value);
    }

    /// <summary>Путь к изображению посылки.</summary>
    public string ImagePath
    {
        get => _imagePath;
        set => this.RaiseAndSetIfChanged(ref _imagePath, value);
    }

    /// <summary>Адрес, по которому находится клиент.</summary>
    public string Address
    {
        get => _address;
        set => this.RaiseAndSetIfChanged(ref _address, value);
    }

    /// <summary>Идентификатор клиента.</summary>
    public ClientOfOrderHelper ClientInfo
    {
        get => _clientInfo;
        set => this.RaiseAndSetIfChanged(ref _clientInfo, value);
    }

    /// <summary>Статус заказа.</summary>
    public PackageStatus Status
    {
        get => _status;
        set => this.RaiseAndSetIfChanged(ref _status, value);
    }

    /// <summary>Уведомление об ошибке.</summary>
    public Interaction<MessageContent, bool> ShowErrorMessage { get; set; } = new();

    #endregion

    /// <summary>Создаёт экземпляр класса <see cref="OrderDescriptionViewModel"/>.</summary>
    /// <param name="postmanHelper">Данные об авторизованном почтальоне.</param>
    /// <param name="postmanGraphQlClient">Клиент GraphQL для сущности "Почтальон".</param>
    /// <param name="packageGraphQlClient">Клиент GraphQL для сущности "Посылка".</param>
    /// <param name="appConfiguration">Конфигурация приложения.</param>
    public OrderDescriptionViewModel(
        PostmanHelper postmanHelper,
        IPostmanGraphQlClient postmanGraphQlClient,
        IPackageGraphQlClient packageGraphQlClient,
        ApplicationConfiguration appConfiguration)
    {
        Activator = new();

        _packageGraphQlClient = packageGraphQlClient;
        SelectOrderCommand = ReactiveCommand.CreateFromTask(() => 
            SetOrderOnPostmanAsync(
                postmanHelper.PostmanId,
                postmanGraphQlClient,
                appConfiguration.ServiceAddress));
    }

    #region Methods

    private async Task SetOrderOnPostmanAsync(
        Guid postmanId,
        IPostmanGraphQlClient postmanGraphQlClient,
        string serviceAddress)
    {
        try
        {
            bool result = await postmanGraphQlClient.ChangePostmanPackageAsync(postmanId, PackageId);

            if(!result)
            {
                await ShowErrorMessage.Handle(new()
                {
                    Title = "Order Change Failed",
                    Message = "Unable to change the order for the specified postman. Please try again."
                });
                Log.Warn($"Failed to change order for Postman ID {postmanId}.");
                return;
            }

            await ChangePackageStatusAsync(serviceAddress);
        }
        catch(GraphQlClientException graphQlEx)
        {
            await ShowErrorMessage.Handle(new()
            {
                Title = "GraphQL Error",
                Message = graphQlEx.Message
            });
            Log.Error(graphQlEx, "Error while changing order for Postman ID {PostmanId}.", postmanId);
        }
        catch(Exception ex)
        {
            await ShowErrorMessage.Handle(new()
            {
                Title = "Unexpected Error",
                Message = "An unexpected error occurred while changing the order. Please try again later."
            });
            Log.Error(ex, "Unexpected error while changing order for Postman ID {PostmanId}.", postmanId);
        }
    }

    private async Task ChangePackageStatusAsync(string serviceAddress)
    {
        try
        {
            bool result = await _packageGraphQlClient.ChangePackageStatusAsync(PackageId, PackageStatus.InWork);

            if(!result)
            {
                Log.Warn($"Failed to change package status for Package ID {PackageId}.");
                await ShowErrorMessage.Handle(new()
                {
                    Title = "Status Change Failed",
                    Message = "Unable to change the package status. Please try again."
                });
            }
            else
            {
                Status = PackageStatus.InWork;
                IsCurrent = true;
            }
        }
        catch(Exception ex)
        {
            await ShowErrorMessage.Handle(new()
            {
                Title = "Status Change Error",
                Message = "An error occurred while changing the package status. Please try again later."
            });
            Log.Error(ex, "Error while changing package status for Package ID {PackageId}.", PackageId);
        }
    }

    #endregion
}