namespace ObserverPattern;

public class Program
{
    public static void Main(string[] args)
    {
        Stock stock = new Stock("ACME");
        PriceDisplay display = new PriceDisplay();
        LowPriceAlert alert = new LowPriceAlert(100m);

        stock.Subscribe(display);
        stock.Subscribe(alert);

        // One change notifies every observer, and each reacts in its own way
        stock.SetPrice(105.00m);
        stock.SetPrice(95.00m);

        // After unsubscribing, the display hears nothing more
        stock.Unsubscribe(display);
        stock.SetPrice(90.00m);
    }
}
