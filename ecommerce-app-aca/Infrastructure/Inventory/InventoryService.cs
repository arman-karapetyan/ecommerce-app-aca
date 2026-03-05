using ecommerce_app_aca.Application.Abstraction;

namespace ecommerce_app_aca.Infrastructure.Inventory;

public class InventoryService : IInventoryService
{
    public int Seed { get; }
    private Random _random;

    public InventoryService()
    {
        Seed = Random.Shared.Next();
        _random = new Random(Seed);
    }

    public bool CheckStock(string product)
    {
        return _random.Next(0, 100) > 50;
    }
}