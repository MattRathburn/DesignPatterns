namespace FactoryPattern;

public abstract class NotificationSender
{
    // The factory method: each subclass decides which notification to create
    protected abstract INotification CreateNotification();

    public void SendReminder(string appointment)
    {
        // This shared logic never names a concrete notification class
        INotification notification = CreateNotification();
        notification.Send($"Reminder: {appointment}");
    }
}
