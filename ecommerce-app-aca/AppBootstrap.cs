using ecommerce_app_aca.Application.Abstraction;
using ecommerce_app_aca.Application.Services;
using ecommerce_app_aca.Configurations;
using ecommerce_app_aca.Domain.Discounts;
using ecommerce_app_aca.Infrastructure.Inventory;
using ecommerce_app_aca.Infrastructure.Logging;
using ecommerce_app_aca.Infrastructure.Notifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ecommerce_app_aca;

public static class AppBootstrap
{
    public static ServiceProvider BuildServiceProvider()
    {
        var (configuration, environment) = BuildConfiguration();

        var dbConfig = configuration.GetSection("Database").Get<DatabaseConfig>() ??
                       throw new Exception("Database configuration `Database` not found");
        var logConfig = configuration.GetSection("Logging").Get<LoggingConfig>() ??
                        throw new Exception("Logging configuration `Logging` not found");

        PrintStartupInfo(environment, dbConfig, logConfig);

        var services = new ServiceCollection();
        ConfigureServices(services, dbConfig, logConfig);
        return services.BuildServiceProvider();
    }

    private static void ConfigureServices(IServiceCollection services, DatabaseConfig dbConfig, LoggingConfig logConfig)
    {
        // services.AddSingleton(LoggerFactory.CreateLogger(logConfig));
        services.AddLogging(logConfig);
        services.AddRepositories(dbConfig);

        services.AddScoped<IInventoryService, InventoryService>();
        services.AddTransient<INotificationService, EmailNotification>();

        services.AddScoped<OrderService>();
        services.AddTransient<DiscountCalculator>();
    }

    private static (IConfigurationRoot configuration, string environment) BuildConfiguration()
    {
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        return (configuration, environment);
    }

    private static void PrintStartupInfo(string environment, DatabaseConfig databaseConfig, LoggingConfig loggingConfig)
    {
        Console.WriteLine("====================================");
        Console.WriteLine("============APP STARTUP=============");
        Console.WriteLine("====================================");
        Console.WriteLine($"Loaded appsettings.json + appsettings.{environment}.json");
        Console.WriteLine($"Database: {databaseConfig.Provider}");
        Console.WriteLine($"Logging: {loggingConfig.Targets}");
        Console.WriteLine("====================================");
    }
}