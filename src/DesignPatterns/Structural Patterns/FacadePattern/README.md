# Facade Pattern

- HomeTheaterFacade
This is the facade. It offers two simple methods, WatchMovie and EndMovie, and runs the right steps on each device in the right order.

- Lights/SoundSystem/Projector
These are the subsystem classes. They do the real work and don't know that the facade exists.

- Client
This is Program. It uses the facade for the common tasks, and can still use a subsystem class directly when it needs more control.

- Uses
This pattern is used to give a simple interface to a group of classes that are complicated to use together. It keeps the steps in one place instead of repeating them in every client.

- When not to use
Avoid it when the classes are already easy to use, because it only adds another layer. Also watch its size: a facade that keeps gaining methods can grow into one class that does everything.

- Compared with Adapter
Both wrap other code. An adapter makes one existing interface match another that the client expects. A facade defines a new, simpler interface, usually over several classes.

## Demo output

```
Lights: 10%
Sound system: on
Sound system: volume 7
Projector: on
Projector: playing Jaws

Snack break
Lights: 50%

Projector: off
Sound system: off
Lights: 100%
```
