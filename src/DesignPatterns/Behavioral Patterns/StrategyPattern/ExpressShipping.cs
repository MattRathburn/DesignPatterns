namespace StrategyPattern;

public class ExpressShipping : IShippingStrategy
{
    public decimal CalculateCost(decimal weightKg)
    {
        return 15.00m + 2.50m * weightKg;
    }
}
