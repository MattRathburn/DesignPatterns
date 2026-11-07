using DecoratorPattern.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.Decorators;

public class AvailabilityDecorator : AbstractDecorator
{
    public int Availability { get; set; } = 0;
    protected List<string> customers = new();

    public AvailabilityDecorator(Beverage beverage, int available) : base(beverage)
    {
        Availability = available;
    }

    public void Order(string name)
    {
        if (Availability > 0)
        {
            Console.WriteLine($"Order placed for {name}");
            customers.Add(name);
            Availability--;
        }
        else
        {
            Console.WriteLine($"Sorry, this item is not available for {name}.");
        }        
    }

    public override void Display()
    {
        base.Display();
        foreach(var cust in customers)
        {
            Console.WriteLine($"Ordered by: {cust}");
        }
    }

    public override object Cost()
    {
        throw new NotImplementedException();
    }
}
