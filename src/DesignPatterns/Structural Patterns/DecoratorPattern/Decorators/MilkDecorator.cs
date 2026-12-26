using DecoratorPattern.Components;

namespace DecoratorPattern.Decorators
{
    public class MilkDecorator : AbstractDecorator
    {
        public MilkDecorator(Beverage beverage) : base(beverage)
        {
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine("Added: Milk");
        }

        public override decimal Cost()
        {
            return base.Cost() + 0.50m;
        }

        public override string GetDescription()
        {
            return $"{base.GetDescription()}, Milk";
        }
    }
}