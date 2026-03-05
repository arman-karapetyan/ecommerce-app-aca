namespace ecommerce_app_aca.Configurations;

[Flags]
public enum LogTargets
{
    None = 0,
    Console = 1, // 2^0
    File = 2, // 2^1
    Color = 4 // 2^2
}