namespace FactoryPattern;

public class PushNotification : INotification
{
    private readonly string _deviceId;

    public PushNotification(string deviceId)
    {
        _deviceId = deviceId;
    }

    public void Send(string message)
    {
        Console.WriteLine($"Push to {_deviceId}: {message}");
    }
}
