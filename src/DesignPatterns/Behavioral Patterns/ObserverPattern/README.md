# Observer Pattern

- Stock
This is the subject. It keeps a list of observers and notifies each of them when its price is set.

- IStockObserver
This is the observer. It is an interface that declares the method the subject calls.

- PriceDisplay/LowPriceAlert
These are the concrete observers. PriceDisplay shows every price, and LowPriceAlert only reacts when the price is below its limit.

- Client
This is Program. It creates the observers and subscribes or unsubscribes them at runtime.

- Uses
This pattern is used when a change in one object should be passed on to others, without that object knowing who they are or how many there are. A new kind of observer can be added without changing Stock.

- When not to use
Avoid it when only one object ever needs to know about the change, because a direct method call is easier to follow. Also remember to unsubscribe: the subject keeps its observers in memory for as long as they are subscribed.

- In everyday C#
The event keyword has this pattern built in. Subscribing is += and unsubscribing is -=. This demo writes it by hand to show how it works.

## Demo output

```
Display: ACME is now $105.00
Display: ACME is now $95.00
Alert: ACME fell below $100.00
Alert: ACME fell below $100.00
```

The last line comes from the drop to $90.00, after the display has unsubscribed.
