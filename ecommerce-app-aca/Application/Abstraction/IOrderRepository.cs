namespace ecommerce_app_aca.Application.Abstraction;

public interface IOrderRepository
{
    void SaveOrder(string orderDetails, double finalPrice);
}