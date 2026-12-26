namespace StrategyPattern;

public class StorePickup : IShippingStrategy
{
    public decimal CalculateCost(decimal weightKg)
    {
        return 0.00m;
    }
}
