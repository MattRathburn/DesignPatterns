using DecoratorPattern.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.Decorators;

public abstract class AbstractDecorator : Beverage
{
    protected Beverage _beverage;

    public AbstractDecorator(Beverage beverage)
    {
        _beverage = beverage;
    }

    public override void Display()
    {
        _beverage.Display();
    }

    public override decimal Cost()
    {
        return _beverage.Cost();
    }

    public override string GetDescription()
    {
        return _beverage.GetDescription();
    }
}
