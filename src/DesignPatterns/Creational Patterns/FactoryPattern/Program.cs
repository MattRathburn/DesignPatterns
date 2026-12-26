namespace FactoryPattern;

public class Program
{
    public static void Main(string[] args)
    {
        NotificationSender[] senders =
        [
            new EmailSender("ann@example.com"),
            new SmsSender("555-0100"),
            new PushSender("anns-phone")
        ];

        // The same call creates a different notification for each sender
        foreach (NotificationSender sender in senders)
        {
            sender.SendReminder("Dentist at 3 PM");
        }
    }
}
