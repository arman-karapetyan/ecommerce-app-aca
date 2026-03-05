using ecommerce_app_aca.Application.Abstraction;
using ecommerce_app_aca.Domain.Discounts;

namespace ecommerce_app_aca.Application.Services;

public class OrderService
{
    private readonly ILogger _logger;
    private readonly IOrderRepository _repository;
    private readonly INotificationService _notificationService;
    private readonly IInventoryService _inventoryService;
    private readonly DiscountCalculator _discountCalculator;

    public OrderService(ILogger logger, IOrderRepository repository, INotificationService notificationService,IInventoryService inventoryService,DiscountCalculator discountCalculator)
    {
        _logger = logger;
        _repository = repository;
        _notificationService = notificationService;
        _inventoryService = inventoryService;
        _discountCalculator = discountCalculator;
    }

    public async Task CreateOrderAsync(string orderDetails,string product, double price,IDiscountStrategy discountStrategy)
    {
        try
        {
            _logger.Log("Starting order creation process...");

            _logger.Log($"Inventory Seed: {_inventoryService.Seed}");
            
            if (!_inventoryService.CheckStock(product))
            {
                _logger.Log($"Product: {product} - Out of stock!");
                return;
            }

            await Task.Delay(500);

            double finalPrice = _discountCalculator.Calculate(discountStrategy, price);
            _logger.Log($"Discount applied. Final price: {finalPrice}");

            bool paymentSuccess = true;

            if (!paymentSuccess)
            {
                _logger.Log($"Order creation failed. Payment failed.");
                return;
            }

            _repository.SaveOrder(orderDetails, finalPrice);
            _notificationService.Notify($"Order created successfully: {orderDetails}");
            _logger.Log("Order creation completed successfully.");

        }
        catch (Exception e)
        {
            _logger.Log($"Order failed: {e.Message}");
        }
    }
}