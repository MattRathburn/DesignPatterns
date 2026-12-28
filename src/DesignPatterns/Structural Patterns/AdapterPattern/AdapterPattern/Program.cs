using AcmePay;

namespace AdapterPattern;

public class Program
{
    public static void Main(string[] args)
    {
        // AcmePayClient doesn't implement IPaymentProcessor, so the adapter wraps it
        IPaymentProcessor processor = new AcmePayAdapter(new AcmePayClient());
        Checkout checkout = new Checkout(processor);

        checkout.CompleteOrder(49.99m);
        checkout.CompleteOrder(750.00m);
    }
}
