using PostSys.Application.Commands.Postmen;
using PostSys.Application.Cqrs.Core;
using PostSys.Application.Exceptions;
using PostSys.Domain.Packages;
using PostSys.Domain.Packages.Checkers;
using PostSys.Domain.Postmen;
using PostSys.Domain.Postmen.Checkers;
using PostSys.Domain.ValueObjects;
using DomainPackageStatus = PostSys.Domain.Contracts.PackageStatus;

namespace PostSys.Application.CommandHandlers.Postmen;

/// <summary>Обработчик назначения текущей посылки почтальону</summary>
public class ChangePostmanCommandHandler(
    IPostmanRepository postmanRepository,
    IPackageRepository packageRepository,
    IPostmanParametersChecker postmanChecker,
    IPackageParametersChecker packageChecker)
    : ICommandHandler<ChangePostmanCommand, bool>
{
    /// <inheritdoc/>
    public async Task<bool> Handle(ChangePostmanCommand command, CancellationToken cancellationToken)
    {
        var postman = await postmanRepository.FindAsync(command.Id, cancellationToken)
            ?? throw new EntityNotFoundException("Postman", command.Id.ToString());

        if (command.PostmanPackageId != Guid.Empty)
        {
            var package = await packageRepository.FindAsync(command.PostmanPackageId, cancellationToken)
                ?? throw new EntityNotFoundException("Package", command.PostmanPackageId.ToString());

            await package.AssignPostmanAsync(postman.Id, packageChecker);

            var inWork = PackageStatus.Create(DomainPackageStatus.InWork);
            if (inWork.IsFailure)
                throw new ArgumentException("Invalid status.");

            if (package.Status.Value != DomainPackageStatus.InWork)
                package.ChangeStatus(inWork.Value);
        }

        await postman.ChangeAsync(command.PostmanPackageId, postmanChecker);

        return true;
    }
}