using ecommerce_app_aca.Application.Abstraction;
using ecommerce_app_aca.Configurations;

namespace ecommerce_app_aca.Infrastructure.Logging;

[LoggerTarget(LogTargets.File)]
public class FileLogger:ILogger
{
    public void Log(string message)
    {
        var content = $"[console] [{DateTime.Now}]: {message}";
        File.AppendAllText("log.txt", $"{content}\n");
    }
}