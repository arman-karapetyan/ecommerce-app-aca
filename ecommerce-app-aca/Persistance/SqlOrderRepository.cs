using ecommerce_app_aca.Application.Abstraction;

namespace ecommerce_app_aca.Persistance;

[Provider("Sql")]
public class SqlOrderRepository : IOrderRepository
{
    private readonly ILogger _logger;

    public SqlOrderRepository(ILogger logger)
    {
        _logger = logger;
    }

    public void SaveOrder(string orderDetails, double finalPrice)
    {
        if (orderDetails.Contains("FAIL"))
        {
            throw new Exception("Database connection lost!");
        }

        _logger.Log($"[SQL] Order saved: {orderDetails}, Final Price: {finalPrice}");
    }
}