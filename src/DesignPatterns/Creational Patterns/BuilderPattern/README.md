# Builder Pattern

- VehicleBuilder
This is the abstract builder. It declares the steps for building a vehicle: frame, engine, wheels and doors.

- CarBuilder/MotorCycleBuilder/ScooterBuilder
These are the concrete builders. Each one implements the steps for its own type of vehicle and holds the result.

- Shop
This is the director. It runs the building steps in a fixed order without knowing which vehicle is being built.

- Vehicle
This is the product. It stores the finished parts and displays them.

- Uses
This pattern is used to create complex objects step by step, when the same steps should be able to produce different results.

- When not to use
Avoid it for simple objects. A constructor or an object initializer is easier to read when there are only a few values to set.
