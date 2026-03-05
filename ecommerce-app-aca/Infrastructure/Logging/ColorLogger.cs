using ecommerce_app_aca.Application.Abstraction;
using ecommerce_app_aca.Configurations;

namespace ecommerce_app_aca.Infrastructure.Logging;

[LoggerTarget(LogTargets.Color)]
public class ColorLogger : ILogger
{
    public void Log(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[console] [{DateTime.Now}]: {message}");
        Console.ResetColor();
    }
}