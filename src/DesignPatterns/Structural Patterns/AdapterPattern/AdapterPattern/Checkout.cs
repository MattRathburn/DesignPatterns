namespace AdapterPattern;

public class Checkout
{
    private readonly IPaymentProcessor _processor;

    public Checkout(IPaymentProcessor processor)
    {
        _processor = processor;
    }

    public void CompleteOrder(decimal total)
    {
        // The checkout only knows our own interface, never AcmePay
        bool paid = _processor.Pay(total);
        Console.WriteLine(paid ? $"Checkout: ${total:F2} paid" : $"Checkout: ${total:F2} declined");
    }
}
