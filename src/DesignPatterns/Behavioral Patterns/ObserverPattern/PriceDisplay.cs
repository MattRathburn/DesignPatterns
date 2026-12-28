namespace ObserverPattern;

public class PriceDisplay : IStockObserver
{
    public void PriceChanged(string symbol, decimal price)
    {
        Console.WriteLine($"Display: {symbol} is now ${price:F2}");
    }
}
