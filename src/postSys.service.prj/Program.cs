using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NLog.Web;
using PostSys.Application.Extensions;
using PostSys.Dal.Extensions;
using PostSys.Framework.Common;
using PostSys.Framework.Common.Logging;
using PostSys.Service.Contracts;
using PostSys.Service.Extensions;
using PostSys.Service.SignalR;

var builder = WebApplication.CreateBuilder(args);

NLogConfigurationProvider.ConfigureNLog(ProfileLocationStorage.LogDirPath);
builder.Host.UseNLog();
UnhandledExceptionsLogging.Subscribe();

var configuration = builder.Configuration;
var environment = builder.Environment;

string databaseConnectionString = GetDatabaseConnectionString();
var services = builder.Services;

services.AddPostSysAuthentication(configuration, environment);
services.AddPostSysRedis(configuration);
services.AddPostSysKafka(configuration);

var signalRBuilder = services.AddSignalR();
var redisConnection = configuration.GetRedisConnectionOrNull();
if (redisConnection is not null)
{
    signalRBuilder.AddStackExchangeRedis(redisConnection, options =>
    {
        options.Configuration.ChannelPrefix = StackExchange.Redis.RedisChannel.Literal("postsys-signalr");
    });
}

services.AddHttpClient();

var healthChecks = services
    .AddHealthChecks()
    .AddNpgSql(databaseConnectionString, tags: [ HealthChecksConstants.ReadinessTag ]);

if (redisConnection is not null)
    healthChecks.AddRedis(redisConnection, name: "redis", tags: [ HealthChecksConstants.ReadinessTag ]);

services.AddCqrs(typeof(ApplicationServiceCollectionExtensions).Assembly);
services.AddDatabase(databaseConnectionString);
services.AddGraphQl(configuration);

ConfigureCors(services);

var app = builder.Build();

var hubContext = app.Services.GetRequiredService<IHubContext<NotificationHub>>();
var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
lifetime.ApplicationStarted.Register(() => _ = hubContext.Clients.All.SendAsync("ReceiveServiceStatus", true));
lifetime.ApplicationStopping.Register(() => _ = hubContext.Clients.All.SendAsync("ReceiveServiceStatus", false));

app.MapHealthChecks("/health").AllowAnonymous();
app.UseCors();
app.UsePostSysAuthentication();
app.UseWebSockets();
app.MapGraphQL();
app.MapHub<NotificationHub>("/notificationHub");
app.Run();


void ConfigureCors(IServiceCollection services)
{
    services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(_ => true)
                .AllowCredentials();
        });
    });
}

string GetDatabaseConnectionString()
{
    string server = configuration["POSTGRES_HOST"] ?? "";
    string port = configuration["POSTGRES_PORT"] ?? "";
    string database = configuration["POSTGRES_DB"] ?? "";
    string user = configuration["POSTGRES_USER"] ?? "";
    string password = configuration["POSTGRES_PASSWORD"] ?? "";

    if(string.IsNullOrEmpty(server) || string.IsNullOrEmpty(port) || string.IsNullOrEmpty(database) ||
        string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password))
    {
        return configuration.GetConnectionString("PostgresConnection") ??
            throw new InvalidOperationException("Database connection string is not specified in the configuration.");
    }
    
    return $"Server={server};Port={port};Database={database};Username={user};Password={password}";
}

/// <summary>Маркер для WebApplicationFactory в интеграционных тестах.</summary>
public partial class Program;