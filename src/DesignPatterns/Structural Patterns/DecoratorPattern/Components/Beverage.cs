
namespace DecoratorPattern.Components;

public abstract class Beverage
{
    public abstract void Display();
    public abstract decimal Cost();

    public abstract string GetDescription();
}
