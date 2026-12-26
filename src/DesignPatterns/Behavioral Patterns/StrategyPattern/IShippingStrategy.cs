namespace StrategyPattern;

public interface IShippingStrategy
{
    decimal CalculateCost(decimal weightKg);
}
