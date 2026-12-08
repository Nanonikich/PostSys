using System;
using System.Threading.Tasks;
using CSharpFunctionalExtensions;
using NUnit.Framework;
using PostSys.Domain.ValueObjects;

namespace PostSys.UnitTests.Packages;

/// <summary>Тесты действий над сущностью "Посылка".</summary>
[TestFixture]
public class PackageMutationsTestFixture
{
    [Test]
    [Description("Проверяет изменение назначений посылки.")]
    public async Task Change_package_success()
    {
        var package = await PackageTestHelper.CreatePackageAsync();
        var mockPackageParametersChecker = PackageTestHelper
            .GetPackageParametersCheckerMock().Object;

        await Assert.DoesNotThrowAsync(
            () => package.ChangeAsync(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), mockPackageParametersChecker));
    }

    [Test]
    [Description("Проверяет изменение габаритов посылки.")]
    public async Task Change_package_dimensions_success()
    {
        var package = await PackageTestHelper.CreatePackageAsync();

        Assert.DoesNotThrow(() => package.ChangeDimensions(Dimensions.Create(22, 16, 16, 89).Value));
    }

    [Test]
    [Description("Проверяет изменение габаритов посылки на некорректные.")]
    public async Task Change_package_dimensions_to_incorrect_impossible()
    {
        var package = await PackageTestHelper.CreatePackageAsync();

        Assert.Throws<ResultFailureException>(() => package.ChangeDimensions(Dimensions.Create(-5, 16, 16, 89).Value));
    }

    [Test]
    [Description("Проверяет изменение адреса доставки.")]
    public async Task Change_package_address_success()
    {
        var package = await PackageTestHelper.CreatePackageAsync();

        Assert.DoesNotThrow(() => package.ChangeAddress(
            Address.Create("Санкт-Петербург", "Невский", "10", null, 177, 80).Value));
    }

    [Test]
    [Description("Проверяет изменение адреса посылки на пустой адрес.")]
    public async Task Change_package_address_to_incorrect_impossible()
    {
        var package = await PackageTestHelper.CreatePackageAsync();

        Assert.Throws<ArgumentNullException>(() => package.ChangeAddress(null!));
    }

    [Test]
    [Description("Проверяет изменение статуса посылки на Delivered.")]
    public async Task Change_package_status_success()
    {
        var package = await PackageTestHelper.CreatePackageAsync();

        Assert.DoesNotThrow(() => package.ChangeStatus(
            PackageStatus.Create(Domain.Contracts.PackageStatus.Delivered).Value));
    }
}