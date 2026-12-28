namespace ObserverPattern;

public class Stock
{
    private readonly string _symbol;
    private readonly List<IStockObserver> _observers = new();

    public Stock(string symbol)
    {
        _symbol = symbol;
    }

    public void Subscribe(IStockObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IStockObserver observer)
    {
        _observers.Remove(observer);
    }

    public void SetPrice(decimal price)
    {
        // The stock doesn't know what its observers do with the new price
        foreach (IStockObserver observer in _observers)
        {
            observer.PriceChanged(_symbol, price);
        }
    }
}
