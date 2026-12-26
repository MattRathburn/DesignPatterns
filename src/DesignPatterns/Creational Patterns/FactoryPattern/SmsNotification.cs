namespace FactoryPattern;

public class SmsNotification : INotification
{
    private readonly string _phoneNumber;

    public SmsNotification(string phoneNumber)
    {
        _phoneNumber = phoneNumber;
    }

    public void Send(string message)
    {
        Console.WriteLine($"SMS to {_phoneNumber}: {message}");
    }
}
