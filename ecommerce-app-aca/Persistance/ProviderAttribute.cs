namespace ecommerce_app_aca.Persistance;

[AttributeUsage(AttributeTargets.Class)]
public class ProviderAttribute : Attribute
{
    public string Provider { get; }

    public ProviderAttribute(string provider)
    {
        Provider = provider;
    }
}