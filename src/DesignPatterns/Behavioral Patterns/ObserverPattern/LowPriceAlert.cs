namespace ObserverPattern;

public class LowPriceAlert : IStockObserver
{
    private readonly decimal _limit;

    public LowPriceAlert(decimal limit)
    {
        _limit = limit;
    }

    public void PriceChanged(string symbol, decimal price)
    {
        if (price < _limit)
        {
            Console.WriteLine($"Alert: {symbol} fell below ${_limit:F2}");
        }
    }
}
