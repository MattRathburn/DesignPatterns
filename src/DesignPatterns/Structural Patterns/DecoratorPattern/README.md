# Decorator Pattern

- Beverage
This is the component. It is an abstract class that declares what both plain and decorated drinks can do.

- Espresso
This is the concrete component. It is the base drink that gets wrapped.

- AbstractDecorator
This is the base decorator. It is a Beverage that also holds a Beverage, and it passes every call on to the drink it wraps.

- MilkDecorator/MochaDecorator
These are concrete decorators. Each one adds its own price and description to those of the drink it wraps.

- AvailabilityDecorator
This is a concrete decorator that adds new behavior: it takes orders until the drink runs out. The demo does not use it.

- Uses
This pattern is used to add behavior to an object at runtime, without needing a subclass for every combination, such as an espresso with milk and mocha.

- When not to use
Avoid it when there are only a few fixed combinations, or when callers need members that only one decorator has. Once an AvailabilityDecorator is wrapped in another decorator, its Order method can no longer be called through the outer object.
