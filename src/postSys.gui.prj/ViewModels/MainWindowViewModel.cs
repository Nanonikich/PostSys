using System;
using System.Reactive;
using System.Reactive.Disposables;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Threading;
using NLog;
using ReactiveUI;
using PostSys.Client.Data.SignalR;
using PostSys.Client.Data.Subscriptions;
using PostSys.Gui.Helpers;
using PostSys.Gui.Services.Dialogs;

namespace PostSys.Gui.ViewModels;

/// <summary>Модель представления главного окна приложения.</summary>
public class MainWindowViewModel : ViewModelBase, IActivatableViewModel
{
    private static readonly ILogger Log = LogManager.GetCurrentClassLogger();

    private bool _firstSignalRState = true;
    private bool _isEnabledComponents;
    private object _currentView = null!;
    private AuthorizationViewModel _authorizationViewModel;
    private OrdersViewModel _ordersViewModel;
    private CurrentOrderViewModel _currentOrderViewModel;
    private ButtonsViewModel _buttonsViewModel;
    private readonly ISignalRClient _signalRClient;
    private readonly PostmanHelper _postmanHelper;
    private readonly CancellationTokenSource _cancellationTokenSource = new();

    #region Properties

    #region Commands

    /// <summary>Команда открытия окна настроек приложения.</summary>
    public ICommand SettingsCommand { get; }

    /// <summary>Команда кнопки, которая открывает окно "О программе".</summary>
    public ICommand InfoCommand { get; }

    #endregion

    /// <inheritdoc/>
    public ViewModelActivator Activator { get; }

    /// <summary>Состояние компонентов окна.</summary>
    public bool IsEnabledComponents
    {
        get => _isEnabledComponents;
        set => this.RaiseAndSetIfChanged(ref _isEnabledComponents, value);
    }

    /// <summary>Выбранное представление.</summary>
    public object CurrentView
    {
        get => _currentView;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            if (_currentView is null || _currentView.GetType() != value.GetType())
            {
                _currentView = value;
                this.RaisePropertyChanged();
            }
        }
    }

    /// <summary>Модель представления авторизации.</summary>
    public AuthorizationViewModel AuthorizationViewModel
    {
        get => _authorizationViewModel;
        set => this.RaiseAndSetIfChanged(ref _authorizationViewModel, value);
    }

    /// <summary>Модель представления списка заказов.</summary>
    public OrdersViewModel OrdersViewModel
    {
        get => _ordersViewModel;
        set => this.RaiseAndSetIfChanged(ref _ordersViewModel, value);
    }

    /// <summary>Модель представления текущего заказа.</summary>
    public CurrentOrderViewModel CurrentOrderViewModel
    {
        get => _currentOrderViewModel;
        set => this.RaiseAndSetIfChanged(ref _currentOrderViewModel, value);
    }

    /// <summary>Модель представления основных кнопок.</summary>
    public ButtonsViewModel ButtonsViewModel
    {
        get => _buttonsViewModel;
        set => this.RaiseAndSetIfChanged(ref _buttonsViewModel, value);
    }

    /// <summary>Взаимодействие с окном настроек.</summary>
    public Interaction<SettingsWindowViewModel, Unit?> ShowSettingsWindow { get; } = new();

    /// <summary>Взаимодействие с окном "О программе".</summary>
    public Interaction<InfoWindowViewModel, Unit?> ShowInfoWindow { get; } = new();

    /// <summary>Взаимодействие с диалоговыми окнами.</summary>
    public DialogServiceInteractions DialogServiceInteractions { get; init; } = new();

    #endregion

    #region .ctor

    /// <summary>Создаёт экземпляр класса <see cref="MainWindowViewModel"/>.</summary>
    /// <param name="signalRClient"><see cref="ISignalRClient"/>.</param>
    /// <param name="subscriptionClient"><see cref="ISubscriptionClient"/>.</param>
    /// <param name="postmenMessageHandler"><see cref="IPostmenMessageHandler"/>.</param>
    /// <param name="serviceAddress">Адрес сервиса.</param>
    /// <param name="postmanHelper">Данные об авторизованном почтальоне.</param>
    /// <param name="settingsWindowViewModel">Модель представления окна настроек.</param>
    /// <param name="infoWindowViewModel">Модель представления окна "О программе".</param>
    public MainWindowViewModel(
        ISignalRClient signalRClient,
        ISubscriptionClient subscriptionClient,
        IPostmenMessageHandler postmenMessageHandler,
        string serviceAddress,
        PostmanHelper postmanHelper,
        SettingsWindowViewModel settingsWindowViewModel,
        InfoWindowViewModel infoWindowViewModel)
    {
        Activator = new();

        _postmanHelper = postmanHelper;
        _signalRClient = signalRClient;
        _signalRClient.ChangeServiceStatusEvent += OnChangeServiceStatusAsync;

        Task.Run(async () => await _signalRClient.StartAsync(serviceAddress, _cancellationTokenSource.Token));
        
        SettingsCommand = ReactiveCommand.CreateFromTask(async () =>
            await ShowGeneralSettingsWindowAsync(settingsWindowViewModel));
        InfoCommand = ReactiveCommand.CreateFromTask(async () => 
            await ShowWindowAboutProgramAsync(infoWindowViewModel));

        this.WhenActivated(d =>
        {
            _ = ActivateAsync(
                d,
                subscriptionClient,
                postmenMessageHandler,
                settingsWindowViewModel);
        });
    }

    #endregion

    private async Task ActivateAsync(
        Action<IDisposable> d,
        ISubscriptionClient subscriptionClient,
        IPostmenMessageHandler postmenMessageHandler,
        SettingsWindowViewModel settingsWindowViewModel)
    {
        CurrentView = AuthorizationViewModel;
        AuthorizationViewModel.SuccessfulAuthorizationEvent += OnSuccessfulAuthorization;
        OrdersViewModel.ClearCurrentOrderEvent += OnClearingCurrentOrder;
        ButtonsViewModel.ButtonClickedEvent += OnClickedButton;
        settingsWindowViewModel.ChangeConfigurationEvent += OnChangeConfigurationAsync;
        postmenMessageHandler.DeletedPostmanEvent += OnDeletedPostman;

        await subscriptionClient.StartConsuming();

        d(Disposable.Create(() =>
        {
            AuthorizationViewModel.SuccessfulAuthorizationEvent -= OnSuccessfulAuthorization;
            OrdersViewModel.ClearCurrentOrderEvent -= OnClearingCurrentOrder;
            ButtonsViewModel.ButtonClickedEvent -= OnClickedButton;
            settingsWindowViewModel.ChangeConfigurationEvent -= OnChangeConfigurationAsync;
            postmenMessageHandler.DeletedPostmanEvent -= OnDeletedPostman;

            subscriptionClient.StopConsuming();

            _signalRClient.ChangeServiceStatusEvent -= OnChangeServiceStatusAsync;
            _ = CleanupAsync();
        }));
    }

    private async Task CleanupAsync()
    {
        await _cancellationTokenSource.CancelAsync();
        _cancellationTokenSource.Dispose();
        await _signalRClient.DisposeAsync();
    }

    private async Task ShowGeneralSettingsWindowAsync(SettingsWindowViewModel settingsWindowViewModel) 
        => await ShowSettingsWindow.Handle(settingsWindowViewModel);

    private async Task ShowWindowAboutProgramAsync(InfoWindowViewModel infoWindowViewModel) 
        => await ShowInfoWindow.Handle(infoWindowViewModel);

    private async Task HandleServiceStatusChangeAsync(bool isAvailableService)
    {
        await Dispatcher.UIThread.InvokeAsync(async () =>
        {
            IsEnabledComponents = isAvailableService;

            await DialogServiceInteractions.ShowErrorMessage.Handle(new()
            {
                Title = isAvailableService ? "Attention" : "Error",
                Message = isAvailableService
                    ? "The service is available again. Restarting the application is recommended."
                    : "Service is not available."
            });
        });
    }

    #region Handlers

    private void OnSuccessfulAuthorization(object? sender, bool result)
    {
        CurrentView = OrdersViewModel;
        ButtonsViewModel.SetButtonEnabled(new() 
        { 
            { "Profile", false },
            { "Orders", true },
            { "Current order", true }
        });
    }

    private void OnClickedButton(object? sender, string buttonTitle)
    {
        if(buttonTitle == "Profile")
        {
            CurrentView = AuthorizationViewModel;
        }
        else if(buttonTitle == "Orders")
        {
            CurrentView = OrdersViewModel;
        }
        else
        {
            CurrentView = CurrentOrderViewModel;
        }
    }

    private void OnClearingCurrentOrder(object? sender, Guid orderId) => CurrentOrderViewModel.Clear();

    private async void OnChangeConfigurationAsync(object? sender, bool isChanged)
    {
        await DialogServiceInteractions.ShowQuestionMessage.Handle(new()
        {
            Title = "Warning",
            Message = "Restart the application!"
        });

        await Task.Delay(3000);

        Environment.Exit(0);
    }

    private async void OnChangeServiceStatusAsync(object? sender, bool isAvailableService)
    {
        if(!IsEnabledComponents && isAvailableService)
        {
            if(_firstSignalRState)
            {
                await Dispatcher.UIThread.InvokeAsync(() => IsEnabledComponents = true);
                return;
            }

            await HandleServiceStatusChangeAsync(isAvailableService);
            Log.Info("Service status is available.");
        }
        else if(IsEnabledComponents && !isAvailableService)
        {
            _firstSignalRState = false;

            await HandleServiceStatusChangeAsync(isAvailableService);
            Log.Error("Service is not available.");
        }
    }

    private async void OnDeletedPostman(object? sender, Guid deletedPostmanId)
    {
        if(deletedPostmanId == _postmanHelper.PostmanId)
        {
            await DialogServiceInteractions.ShowQuestionMessage.Handle(new()
            {
                Title = "Error",
                Message = "Account has been deleted"
            });

            await Task.Delay(3000);

            Environment.Exit(0);
        }
    }

    #endregion
}