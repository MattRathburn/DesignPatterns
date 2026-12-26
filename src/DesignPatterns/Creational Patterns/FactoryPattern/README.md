# Factory Pattern

This is the Factory Method version of the pattern.

- INotification
This is the product. It is an interface that declares what every notification can do.

- EmailNotification/SmsNotification/PushNotification
These are the concrete products. Each one sends a message in its own way.

- NotificationSender
This is the creator. It declares the factory method, CreateNotification, and contains the shared logic that uses the result.

- EmailSender/SmsSender/PushSender
These are the concrete creators. Each one overrides CreateNotification to create its own type of notification.

- Uses
This pattern is used when shared logic needs an object, but subclasses should decide which class to create. A new type can be added without changing NotificationSender.

- When not to use
Avoid it when there is only one type to create, or when creating the object is just a simple constructor call. Each new product usually needs its own creator class too.

- Compared with a simple factory
A simple factory is one method with a switch that returns the right object. It needs fewer classes, but the switch has to change for every new type.

## Demo output

```
Email to ann@example.com: Reminder: Dentist at 3 PM
SMS to 555-0100: Reminder: Dentist at 3 PM
Push to anns-phone: Reminder: Dentist at 3 PM
```
