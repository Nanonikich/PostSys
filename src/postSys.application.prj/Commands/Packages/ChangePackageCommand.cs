using PostSys.Application.Cqrs.Core;

namespace PostSys.Application.Commands.Packages;

/// <summary>Команда изменения назначений посылки.</summary>
/// <param name="Id">Идентификатор посылки.</param>
/// <param name="SenderClientId">Клиент-отправитель.</param>
/// <param name="RecipientClientId">Клиент-получатель.</param>
/// <param name="PostmanId">Назначенный почтальон.</param>
public record ChangePackageCommand(
    Guid Id,
    Guid SenderClientId,
    Guid RecipientClientId,
    Guid? PostmanId) : ICommand<bool>;