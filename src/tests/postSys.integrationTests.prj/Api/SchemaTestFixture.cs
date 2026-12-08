using System.Threading.Tasks;
using HotChocolate.Execution;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Snapshooter;
using Snapshooter.NUnit;
using PostSys.Service.Extensions;

namespace PostSys.IntegrationTests.Api;

/// <summary>Определяет набор тестов для проверки схемы GraphQL.</summary>
[TestFixture]
public class SchemaTestFixture
{
    [Test]
    [Description("Проверяет схему GraphQL.")]
    public async Task Matching_schema()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
            [
                new("Redis:Enabled", "false")
            ])
            .Build();

        var schema = await new ServiceCollection()
            .AddLogging()
            .AddSingleton<IConfiguration>(configuration)
            .AddGraphQl(configuration)
            .BuildSchemaAsync();
        var fullName = new NUnitSnapshotFullNameReader().ReadSnapshotFullName();
        var schemaString = schema.ToString();
        schemaString.MatchSnapshot(new SnapshotFullName("schema.graphql", fullName.FolderPath));
    }
}