using PostSys.Dal.Persistence;
using PostSys.IntegrationTests.Docker.Database;

namespace PostSys.IntegrationTests.Api;

/// <summary>Определяет инициализацию SUT.</summary>
[SetUpFixture]
internal class SutSetup : PostgreSqlContainerSetup<Program, WriteDbContext>;