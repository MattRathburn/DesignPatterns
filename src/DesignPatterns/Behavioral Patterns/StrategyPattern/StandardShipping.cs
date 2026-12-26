namespace StrategyPattern;

public class StandardShipping : IShippingStrategy
{
    public decimal CalculateCost(decimal weightKg)
    {
        return 5.00m + 1.00m * weightKg;
    }
}
