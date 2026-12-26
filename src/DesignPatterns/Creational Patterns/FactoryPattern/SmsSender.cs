namespace FactoryPattern;

public class SmsSender : NotificationSender
{
    private readonly string _phoneNumber;

    public SmsSender(string phoneNumber)
    {
        _phoneNumber = phoneNumber;
    }

    protected override INotification CreateNotification()
    {
        return new SmsNotification(_phoneNumber);
    }
}
