using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace PostSys.Service.SignalR;

/// <summary>Хаб уведомлений о доступности сервиса.</summary>
public class NotificationHub : Hub
{
    /// <summary>Уведомляет о состоянии сервиса.</summary>
    /// <param name="isAvailable">Доступен ли сервис.</param>
    public Task NotifyServiceStatus(bool isAvailable)
        => Clients.All.SendAsync("ReceiveServiceStatus", isAvailable, Context.ConnectionAborted);
}