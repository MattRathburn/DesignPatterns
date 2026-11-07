using DecoratorPattern.Components;

namespace DecoratorPattern
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Create a simple coffee
            Beverage beverage = new Espresso();
            Console.WriteLine($"{beverage.GetDescription()} ${beverage.Cost()}");
            // Add milk to the coffee
            beverage = new MilkDecorator(beverage);
            Console.WriteLine($"{beverage.GetDescription()} ${beverage.Cost()}");
            // Add mocha to the coffee
            beverage = new MochaDecorator(beverage);
            Console.WriteLine($"{beverage.GetDescription()} ${beverage.Cost()}");
        }
    }

}
