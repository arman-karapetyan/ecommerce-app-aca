using ecommerce_app_aca.Application.Abstraction;

namespace ecommerce_app_aca.Persistance;

[Provider("InMemory")]
public class InMemoryOrderRepository:IOrderRepository
{
    private readonly ILogger _logger;
    private readonly List<string> _orders = new List<string>();

    public InMemoryOrderRepository(ILogger logger)
    {
        _logger = logger;
    }
    
    public void SaveOrder(string orderDetails, double finalPrice)
    {
        _orders.Add($"{orderDetails} - {finalPrice}");
        _logger.Log($"[InMemory] Order saved: {orderDetails}, Final Price: {finalPrice}");
    }
}