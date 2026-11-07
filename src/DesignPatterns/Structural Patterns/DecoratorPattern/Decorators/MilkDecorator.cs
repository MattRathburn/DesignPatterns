using DecoratorPattern.Components;

namespace DecoratorPattern.Decorators
{
    public class MilkDecorator : Beverage
    {
        private Beverage beverage;

        public MilkDecorator(Beverage beverage)
        {
            this.beverage = beverage;
        }

        public override void Display()
        {
            throw new NotImplementedException();
        }

        public override object Cost()
        {
            throw new NotImplementedException();
        }
    }
}