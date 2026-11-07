
namespace DecoratorPattern.Components;

public abstract class Beverage
{
    public abstract void Display();
    public abstract object Cost();

    public object GetDescription()
    {
        throw new NotImplementedException();
    }
}
