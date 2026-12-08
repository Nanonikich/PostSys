using PostSys.Application.Contracts;
using PostSys.Application.Cqrs.Core;
using PostSys.Domain.Contracts;

namespace PostSys.Application.Commands.Packages;

/// <summary>Команда создания посылки.</summary>
/// <param name="Dimensions">Габариты.</param>
/// <param name="Address">Адрес доставки.</param>
/// <param name="Status">Начальный статус.</param>
/// <param name="SenderClientId">Клиент-отправитель.</param>
/// <param name="RecipientClientId">Клиент-получатель.</param>
/// <param name="PostmanId">Назначенный почтальон.</param>
public record CreatePackageCommand(
    DimensionsDto Dimensions,
    AddressDto Address,
    PackageStatus Status,
    Guid SenderClientId,
    Guid RecipientClientId,
    Guid? PostmanId) : ICommand<Guid>;