using ecommerce_app_aca.Application.Abstraction;
using ecommerce_app_aca.Application.Services;
using ecommerce_app_aca.Domain.Discounts;
using Microsoft.Extensions.DependencyInjection;

namespace ecommerce_app_aca;

class Program
{
    static async Task Main(string[] args)
    {
        using var provider = AppBootstrap.BuildServiceProvider();

        await SimulateOperation(provider, "Order #1", "Macbook Pro M4", 2000, new RegularDiscount());
        await SimulateOperation(provider, "Order #2", "iPhone 17 Pro Max", 2500, new PremiumDiscount());
    }

    static async Task SimulateOperation(ServiceProvider provider, string orderDetails, string product, double price, IDiscountStrategy discount)
    {
        using var scope = provider.CreateScope();
        var orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
        await orderService.CreateOrderAsync(orderDetails, product, price,discount);
    }
}