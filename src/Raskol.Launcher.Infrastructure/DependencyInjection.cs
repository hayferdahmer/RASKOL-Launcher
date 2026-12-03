using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Raskol.Launcher.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddLauncherInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var postgresConnection = configuration.GetConnectionString("PostgreSql");
        var redisConnection = configuration.GetConnectionString("Redis");

        if (string.IsNullOrWhiteSpace(postgresConnection))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:PostgreSql must be configured.");
        }

        if (string.IsNullOrWhiteSpace(redisConnection))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:Redis must be configured.");
        }

        services.AddDbContext<LauncherDbContext>(
            options => options.UseNpgsql(postgresConnection));

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnection;
            options.InstanceName = "RaskolLauncher:";
        });

        return services;
    }
}
