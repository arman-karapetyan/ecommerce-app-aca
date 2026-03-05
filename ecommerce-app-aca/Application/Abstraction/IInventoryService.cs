namespace ecommerce_app_aca.Application.Abstraction;

public interface IInventoryService
{
    int Seed { get; }
    bool CheckStock(string product);
}