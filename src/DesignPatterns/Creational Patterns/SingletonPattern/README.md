# Singleton Pattern

Each class has a private constructor and a static Instance property, so other code can only get the one shared instance.

- SingletonDoNotUse
This is a deliberate example of what not to do. It is not thread safe: two threads can both see that the instance is null and each create one.

- SingletonThreadSafe
This uses a lock so that only one thread can create the instance. It is safe, but it takes the lock every time the instance is read.

- SingletonLazy
This uses `Lazy<T>`, which is thread safe by default and creates the instance the first time it is needed. Prefer this version.

- Uses
This pattern is used when exactly one instance of a class should exist and be shared, such as an in-memory cache.

- When not to use
Avoid it when the class holds state that changes or needs to be replaced in tests. It acts as a global variable and hides dependencies. In modern .NET, registering the class as a singleton with dependency injection is usually better.
