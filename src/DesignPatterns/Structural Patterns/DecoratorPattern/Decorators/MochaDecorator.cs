using DecoratorPattern.Components;

namespace DecoratorPattern.Decorators
{
    public class MochaDecorator : AbstractDecorator
    {
        public MochaDecorator(Beverage beverage) : base(beverage)
        {
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine("Added: Mocha");
        }

        public override decimal Cost()
        {
            return base.Cost() + 0.75m;
        }

        public override string GetDescription()
        {
            return $"{base.GetDescription()}, Mocha";
        }
    }
}