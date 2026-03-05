using ecommerce_app_aca.Configurations;

namespace ecommerce_app_aca.Infrastructure.Logging;

[AttributeUsage(AttributeTargets.Class)]
public class LoggerTargetAttribute : Attribute
{
    public LogTargets Target { get; }

    public LoggerTargetAttribute(LogTargets target)
    {
        Target = target;
    }
}