namespace ObserverPattern;

public interface IStockObserver
{
    void PriceChanged(string symbol, decimal price);
}
