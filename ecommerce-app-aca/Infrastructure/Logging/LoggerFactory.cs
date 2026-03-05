/*using ecommerce_app_aca.Application.Abstraction;
using ecommerce_app_aca.Configurations;

namespace ecommerce_app_aca.Infrastructure.Logging;

public static class LoggerFactory
{
    public static ILogger CreateLogger(LoggingConfig config)
    {
        if (config.Targets.HasFlag(LogTargets.Console) && config.Targets.HasFlag(LogTargets.File))
        {
            return new CompositeLogger(new ConsoleLogger(), new FileLogger());
        }

        if (config.Targets.HasFlag(LogTargets.Console))
        {
            return new ConsoleLogger();
        }

        if (config.Targets.HasFlag(LogTargets.File))
        {
            return new FileLogger();
        }

        throw new Exception("No log targets specified");
    }
}*/