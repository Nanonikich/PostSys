using System;
using System.Threading;
using System.Threading.Tasks;
using HotChocolate;
using HotChocolate.Types;
using MediatR;
using PostSys.Application.Commands.Packages;
using PostSys.Application.Contracts;
using PostSys.Service.Converters;
using PostSys.Service.GraphQL.Attributes;
using DomainPackageStatus = PostSys.Domain.Contracts.PackageStatus;
using ReadAddress = PostSys.ReadModels.Helpers.Address;
using ReadDimensions = PostSys.ReadModels.Helpers.Dimensions;
using ReadPackageStatus = PostSys.ReadModels.Contracts.PackageStatus;

namespace PostSys.Service.Api.Packages;

/// <summary>Мутации для сущности "Посылка".</summary>
[MutationType]
public static class Mutations
{
    /// <summary>Создаёт посылку от отправителя к получателю.</summary>
    /// <param name="dimensions">Параметры посылки.</param>
    /// <param name="address">Адрес.</param>
    /// <param name="status">Статус.</param>
    /// <param name="senderClientId">Идентификатор клиента-отправителя.</param>
    /// <param name="recipientClientId">Идентификатор клиента-получателя.</param>
    /// <param name="postmanId">Идентификатор почтальона.</param>
    /// <param name="sender"><see cref="ISender"/>.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Идентификатор созданной посылки.</returns>
    [UseCreateMutationConvention]
    public static Task<Guid> CreatePackageAsync(
        ReadDimensions dimensions,
        ReadAddress address,
        ReadPackageStatus status,
        Guid senderClientId,
        Guid recipientClientId,
        Guid? postmanId,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        return sender.Send(
            new CreatePackageCommand(
                ToDto(dimensions),
                ToDto(address),
                EnumConverter<ReadPackageStatus, DomainPackageStatus>.Convert(status),
                senderClientId,
                recipientClientId,
                postmanId),
            cancellationToken);
    }

    /// <summary>Обновляет назначения посылки (отправитель, получатель, почтальон).</summary>
    /// <param name="id">Идентификатор посылки.</param>
    /// <param name="senderClientId">Идентификатор клиента-отправителя.</param>
    /// <param name="recipientClientId">Идентификатор клиента-получателя.</param>
    /// <param name="postmanId">Идентификатор почтальона для обновления.</param>
    /// <param name="sender"><see cref="ISender"/>.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Успешность выполнения запроса.</returns>
    [UseSuccessMutationConvention]
    public static Task<bool> ChangePackageAsync(
        Guid id,
        Guid senderClientId,
        Guid recipientClientId,
        Guid? postmanId,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        return sender.Send(
            new ChangePackageCommand(id, senderClientId, recipientClientId, postmanId),
            cancellationToken);
    }

    /// <summary>Обновляет габариты посылки.</summary>
    /// <param name="id">Идентификатор посылки.</param>
    /// <param name="dimensions">Габариты посылки для обновления.</param>
    /// <param name="sender"><see cref="ISender"/>.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Успешность выполнения запроса.</returns>
    [UseSuccessMutationConvention]
    public static Task<bool> ChangePackageDimensionsAsync(
        Guid id,
        ReadDimensions dimensions,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        return sender.Send(new ChangePackageDimensionsCommand(id, ToDto(dimensions)), cancellationToken);
    }

    /// <summary>Обновляет адрес доставки.</summary>
    /// <param name="id">Идентификатор посылки.</param>
    /// <param name="address">Адрес доставки посылки для обновления.</param>
    /// <param name="sender"><see cref="ISender"/>.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Успешность выполнения запроса.</returns>
    [UseSuccessMutationConvention]
    public static Task<bool> ChangePackageAddressAsync(
        Guid id,
        ReadAddress address,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        return sender.Send(new ChangePackageAddressCommand(id, ToDto(address)), cancellationToken);
    }

    /// <summary>Обновляет статус посылки.</summary>
    /// <param name="id">Идентификатор посылки.</param>
    /// <param name="status">Статус посылки для обновления.</param>
    /// <param name="sender"><see cref="ISender"/>.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Успешность выполнения запроса.</returns>
    [UseSuccessMutationConvention]
    public static Task<bool> ChangePackageStatusAsync(
        Guid id,
        ReadPackageStatus status,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        return sender.Send(
            new ChangePackageStatusCommand(
                id,
                EnumConverter<ReadPackageStatus, DomainPackageStatus>.Convert(status)),
            cancellationToken);
    }

    /// <summary>Удаляет посылку.</summary>
    /// <param name="id">Идентификатор посылки.</param>
    /// <param name="sender"><see cref="ISender"/>.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Успешность выполнения запроса.</returns>
    [UseSuccessMutationConvention]
    public static Task<bool> DeletePackageAsync(
        Guid id,
        [Service] ISender sender,
        CancellationToken cancellationToken)
    {
        return sender.Send(new DeletePackageCommand(id), cancellationToken);
    }

    private static DimensionsDto ToDto(ReadDimensions dimensions) =>
        new(dimensions.Length, dimensions.Width, dimensions.Height, dimensions.Weight);

    private static AddressDto ToDto(ReadAddress address) =>
        new(address.City, address.Street, address.Building, address.Apartment, address.Longitude, address.Latitude);
}