# Adapter Pattern

This pattern has two projects. AcmePay stands in for a third-party library whose code can't be changed, and AdapterPattern is our own code.

- IPaymentProcessor
This is the target. It is the interface that our code wants to use: pay an amount in dollars and get back true or false.

- AcmePayClient
This is the adaptee. It does the job, but with an incompatible interface: it needs a currency code and an amount in cents, and it returns a status code.

- AcmePayAdapter
This is the adapter. It implements IPaymentProcessor, wraps an AcmePayClient, and translates between the two.

- Checkout
This is the client. It only knows IPaymentProcessor, so it never depends on AcmePay.

- Uses
This pattern is used to work with a class whose interface doesn't match what our code expects, especially when that class can't be changed. Switching to another payment library only needs a new adapter.

- When not to use
Avoid it when both sides are our own code and one of them can simply be changed to match.

- Compared with Decorator and Proxy
All three wrap another object. An adapter changes the interface. A decorator keeps the interface and adds behavior. A proxy keeps the interface and controls access.

## Demo output

AcmePay declines any charge over $500.

```
AcmePay: charging 4999 cents in USD
Checkout: $49.99 paid
AcmePay: charging 75000 cents in USD
Checkout: $750.00 declined
```
