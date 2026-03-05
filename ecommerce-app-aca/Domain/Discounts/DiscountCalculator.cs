namespace ecommerce_app_aca.Domain.Discounts;

public class DiscountCalculator
{
    public double Calculate(IDiscountStrategy strategy, double price) => strategy.Apply(price);
}