using System.Reflection;
using ecommerce_app_aca.Application.Abstraction;
using ecommerce_app_aca.Configurations;
using ecommerce_app_aca.Infrastructure.Logging;
using ecommerce_app_aca.Persistance;
using Microsoft.Extensions.DependencyInjection;

namespace ecommerce_app_aca;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLogging(this IServiceCollection services, LoggingConfig loggingConfig)
    {
        var loggerTypes = typeof(ILogger).Assembly.GetTypes()
            .Where(t => typeof(ILogger).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

        var selectedLoggers = new List<ILogger>();

        foreach (Type loggerType in loggerTypes)
        {
            var attribute = loggerType.GetCustomAttribute<LoggerTargetAttribute>();
            if (attribute != null && loggingConfig.Targets.HasFlag(attribute.Target))
            {
                var instance = (ILogger)Activator.CreateInstance(loggerType)!;
                selectedLoggers.Add(instance);
            }
        }

        switch (selectedLoggers.Count)
        {
            case 0:
                throw new Exception("Unable to find logger implementations");
            case 1:
                services.AddSingleton(selectedLoggers[0]);
                break;
            case > 1:
                services.AddSingleton<ILogger>(new CompositeLogger(selectedLoggers.ToArray()));
                break;
        }

        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services, DatabaseConfig databaseConfig)
    {
        var repoTypes = typeof(IOrderRepository).Assembly.GetTypes()
            .Where(t => typeof(IOrderRepository).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
        foreach (var type in repoTypes)
        {
            var attr = type.GetCustomAttribute<ProviderAttribute>();
            if (attr != null &&
                string.Equals(attr.Provider, databaseConfig.Provider, StringComparison.OrdinalIgnoreCase))
            {
                services.AddScoped(typeof(IOrderRepository), type);
                break;
            }
        }

        return services;
    }
}