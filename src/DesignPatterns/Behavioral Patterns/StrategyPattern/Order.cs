namespace StrategyPattern;

public class Order
{
    private readonly decimal _weightKg;
    private IShippingStrategy _shipping;

    public Order(decimal weightKg, IShippingStrategy shipping)
    {
        _weightKg = weightKg;
        _shipping = shipping;
    }

    public void SetShipping(IShippingStrategy shipping)
    {
        _shipping = shipping;
    }

    public decimal GetShippingCost()
    {
        // The order doesn't know which strategy it has, so it needs no if or switch
        return _shipping.CalculateCost(_weightKg);
    }
}
