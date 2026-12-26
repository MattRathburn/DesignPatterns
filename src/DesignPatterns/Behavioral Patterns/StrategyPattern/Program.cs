namespace StrategyPattern;

public class Program
{
    public static void Main(string[] args)
    {
        // The client chooses the strategy
        Order order = new Order(4m, new StandardShipping());
        Console.WriteLine($"Standard shipping: ${order.GetShippingCost():F2}");

        // The same order can switch to another strategy at runtime
        order.SetShipping(new ExpressShipping());
        Console.WriteLine($"Express shipping: ${order.GetShippingCost():F2}");

        order.SetShipping(new StorePickup());
        Console.WriteLine($"Store pickup: ${order.GetShippingCost():F2}");
    }
}
