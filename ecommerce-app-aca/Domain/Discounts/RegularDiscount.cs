namespace ecommerce_app_aca.Domain.Discounts;

public class RegularDiscount : IDiscountStrategy
{
    public double Apply(double price)
    {
        return price * 0.9;
    }
}