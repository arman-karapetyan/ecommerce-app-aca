namespace ecommerce_app_aca.Domain.Discounts;

public interface IDiscountStrategy
{
    double Apply(double price);
}