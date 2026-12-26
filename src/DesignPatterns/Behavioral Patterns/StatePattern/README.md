# State Pattern

- Context
This is the class that the client uses. It holds the current state and passes each request on to it.

- State
This is an abstract class that declares the requests every state must handle. It keeps a reference to the Context so that a state can switch the Context to another state.

- ConcreteStateA/B
These classes handle the requests in their own way. ConcreteStateA moves the Context to ConcreteStateB after request 1, and ConcreteStateB moves it back after request 2.

- Uses
This pattern is used when an object must behave differently depending on its state. It replaces large if or switch statements that check the state in every method.

- When not to use
Avoid it when there are only a few states that rarely change. An enum and a switch are simpler.
