namespace FactoryPattern;

public class PushSender : NotificationSender
{
    private readonly string _deviceId;

    public PushSender(string deviceId)
    {
        _deviceId = deviceId;
    }

    protected override INotification CreateNotification()
    {
        return new PushNotification(_deviceId);
    }
}
