namespace FactoryPattern;

public class EmailNotification : INotification
{
    private readonly string _address;

    public EmailNotification(string address)
    {
        _address = address;
    }

    public void Send(string message)
    {
        Console.WriteLine($"Email to {_address}: {message}");
    }
}
