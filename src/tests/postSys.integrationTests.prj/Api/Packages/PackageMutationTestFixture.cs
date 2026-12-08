using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Snapshooter.NUnit;
using PostSys.IntegrationTests.Api.Clients;
using PostSys.IntegrationTests.Api.Extensions;
using PostSys.IntegrationTests.Api.Postmen;
using PostSys.IntegrationTests.Extensions;

namespace PostSys.IntegrationTests.Api.Packages;

/// <summary>Представляет набор тестов мутаций посылок.</summary>
[TestFixture]
public class PackageMutationTestFixture : ApiHandlerTestFixtureBase
{
    [Test]
    [Description("Проверяет создание посылки.")]
    public async Task Create_package_success()
    {
        var result = await PackageTestHelper.CreatePackageAsync(RequestExecutor);

        var id = result.GetIdFromResult<Guid>("createPackage");
        result = await PackageTestHelper.GetPackageByIdAsync(RequestExecutor, id);
        result.AssertErrors();
        result.MatchSnapshot(opt => opt.IgnoreAllFields("id")
                                       .IgnoreAllFields("packageClientId")
                                       .IgnoreAllFields("recipientClientId")
                                       .IgnoreAllFields("packagePostmanId"));
    }

    [Test]
    [Description("Проверяет изменение назначений посылки.")]
    public async Task Change_package_success()
    {
        var result = await PackageTestHelper.CreatePackageAsync(RequestExecutor);
        var id = result.GetIdFromResult<Guid>("createPackage");
        var senderClientId = (await ClientTestHelper.CreateClientAsync(RequestExecutor))
            .GetIdFromResult<Guid>("createClient");
        var recipientClientId = (await ClientTestHelper.CreateClientAsync(RequestExecutor))
            .GetIdFromResult<Guid>("createClient");
        var postmanId = (await PostmanTestHelper.CreatePostmanAsync(RequestExecutor))
            .GetIdFromResult<Guid>("createPostman");

        result = await PackageTestHelper.ChangePackageAsync(
            RequestExecutor,
            id,
            senderClientId,
            recipientClientId,
            postmanId);

        result.AssertErrors();
        result.MatchSnapshot();
    }

    [Test]
    [Description("Проверяет изменение данных посылки на несуществующие.")]
    public async Task Change_package_if_data_is_null_impossible()
    {
        var result = await PackageTestHelper.CreatePackageAsync(RequestExecutor);
        var id = result.GetIdFromResult<Guid>("createPackage");
        PackageCheckerMock
            .Setup(service => service.CheckExistenceOfClientAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        result = await PackageTestHelper.ChangePackageAsync(
            RequestExecutor,
            id,
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid());

        result.MatchSnapshot();
    }

    [Test]
    [Description("Проверяет изменение габаритов посылки.")]
    public async Task Change_package_dimensions_success()
    {
        var result = await PackageTestHelper.CreatePackageAsync(RequestExecutor);
        var id = result.GetIdFromResult<Guid>("createPackage");

        result = await PackageTestHelper.ChangePackageDimensionsAsync(RequestExecutor, id, new()
        {
            Length = 30,
            Width = 18,
            Height = 22,
            Weight = 42
        });

        result.AssertErrors();
        result.MatchSnapshot();
    }

    [Test]
    [Description("Проверяет изменение габаритов посылки на некорректные.")]
    public async Task Change_package_dimensions_to_incorrect_impossible()
    {
        var result = await PackageTestHelper.CreatePackageAsync(RequestExecutor);
        var id = result.GetIdFromResult<Guid>("createPackage");

        result = await PackageTestHelper.ChangePackageDimensionsAsync(RequestExecutor, id, new()
        {
            Length = -5,
            Width = 16,
            Height = 16,
            Weight = 89
        });

        result.MatchSnapshot();
    }

    [Test]
    [Description("Проверяет изменение адреса доставки.")]
    public async Task Change_package_address_success()
    {
        var result = await PackageTestHelper.CreatePackageAsync(RequestExecutor);
        var id = result.GetIdFromResult<Guid>("createPackage");

        result = await PackageTestHelper.ChangePackageAddressAsync(RequestExecutor, id, new()
        {
            City = "Казань",
            Street = "Баумана",
            Building = "5",
            Apartment = "3",
            Longitude = 135,
            Latitude = 148
        });

        result.AssertErrors();
        result.MatchSnapshot();
    }

    [Test]
    [Description("Проверяет изменение статуса посылки.")]
    public async Task Change_package_status_success()
    {
        var result = await PackageTestHelper.CreatePackageAsync(RequestExecutor);
        var id = result.GetIdFromResult<Guid>("createPackage");

        result = await PackageTestHelper.ChangePackageStatusAsync(
            RequestExecutor,
            id,
            ReadModels.Contracts.PackageStatus.OnWarehouse);

        result.AssertErrors();
        result.MatchSnapshot();
    }

    [Test]
    [Description("Проверяет удаление посылки.")]
    public async Task Delete_package_success()
    {
        var firstPackage = await PackageTestHelper.CreatePackageAsync(RequestExecutor);
        var firstId = firstPackage.GetIdFromResult<Guid>("createPackage");
        await PackageTestHelper.CreatePackageAsync(
            RequestExecutor,
            new() { Length = 28, Width = 14, Height = 28, Weight = 32 },
            new()
            {
                City = "Новосибирск",
                Street = "Ленина",
                Building = "2",
                Longitude = 32,
                Latitude = 22
            });

        await PackageTestHelper.DeletePackageAsync(RequestExecutor, firstId);

        var result = await RequestExecutor.GetPackagesAsync();
        result.AssertErrors();
        result.MatchSnapshot(opt => opt.IgnoreAllFields("id")
                                       .IgnoreAllFields("packageClientId")
                                       .IgnoreAllFields("recipientClientId")
                                       .IgnoreAllFields("packagePostmanId"));
    }
}