using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Snapshooter.NUnit;
using PostSys.IntegrationTests.Api.Extensions;
using PostSys.IntegrationTests.Extensions;
using PostSys.ReadModels;

namespace PostSys.IntegrationTests.Api.Packages;

/// <summary>Представляет набор тестов для запросов посылок.</summary>
[TestFixture]
public class PackageQueryTestFixture : ApiHandlerTestFixtureBase
{
    [Test]
    [Description("Проверяет получение посылок по идентификатору.")]
    public async Task Getting_packages_by_id()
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
    [Description("Проверяет получение списка посылок.")]
    public async Task Getting_packages_list()
    {
        var inputs = new List<Package>
        {
            new()
            {
                Dimensions = new() { Length = 28, Width = 14, Height = 28, Weight = 32 },
                Address = new()
                {
                    City = "Москва",
                    Street = "Арбат",
                    Building = "10",
                    Longitude = 32,
                    Latitude = 22
                }
            },
            new()
            {
                Dimensions = new() { Length = 30, Width = 20, Height = 22, Weight = 42 },
                Address = new()
                {
                    City = "Казань",
                    Street = "Баумана",
                    Building = "5",
                    Longitude = 135,
                    Latitude = 148
                }
            }
        };

        foreach (var input in inputs)
            await PackageTestHelper.CreatePackageAsync(RequestExecutor, input.Dimensions, input.Address);

        var result = await RequestExecutor.GetPackagesAsync();

        result.AssertErrors();
        result.MatchSnapshot(opt => opt.IgnoreAllFields("id")
                                       .IgnoreAllFields("packageClientId")
                                       .IgnoreAllFields("recipientClientId")
                                       .IgnoreAllFields("packagePostmanId"));
    }
}