using ecommerce_app_aca.Application.Abstraction;
using ecommerce_app_aca.Configurations;

namespace ecommerce_app_aca.Infrastructure.Logging;

[LoggerTarget(LogTargets.Console)]
public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[console] [{DateTime.Now}]: {message}");
    }
}