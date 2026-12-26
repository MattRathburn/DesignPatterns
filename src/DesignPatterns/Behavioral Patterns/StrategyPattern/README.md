# Strategy Pattern

- IShippingStrategy
This is the strategy. It is an interface that declares how to calculate a shipping cost.

- StandardShipping/ExpressShipping/StorePickup
These are the concrete strategies. Each one calculates the cost in its own way.

- Order
This is the context. It holds a strategy and asks it for the cost, without knowing which one it has.

- Client
This is Program. It chooses the strategy and can swap it at runtime.

- Uses
This pattern is used when there are several ways to do the same job and the choice is made at runtime. It replaces if or switch statements that pick an algorithm, and a new option can be added without changing Order.

- When not to use
Avoid it when there is only one algorithm, or a few that rarely change. In C#, passing a `Func<decimal, decimal>` is often enough when a strategy is a single small calculation.

- Compared with State
The two look alike in code. With Strategy, the client picks the algorithm and the strategies don't know about each other. With State, the states themselves decide when to switch.

## Demo output

For an order that weighs 4 kg:

```
Standard shipping: $9.00
Express shipping: $25.00
Store pickup: $0.00
```
