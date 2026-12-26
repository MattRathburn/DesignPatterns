namespace FactoryPattern;

public class EmailSender : NotificationSender
{
    private readonly string _address;

    public EmailSender(string address)
    {
        _address = address;
    }

    protected override INotification CreateNotification()
    {
        return new EmailNotification(_address);
    }
}
