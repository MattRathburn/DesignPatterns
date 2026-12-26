using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.Components;

public class Espresso : Beverage
{

    private readonly string _description;

    public Espresso(string description = "Espresso")
    {
        _description = description;
    }

    public override decimal Cost()
    {
        return 2.00m;
    }

    public override string GetDescription()
    {
        return _description;
    }

    public override void Display()
    {
        Console.WriteLine("Espresso: ");
        Console.WriteLine($"Description: {_description}");
    }
}
