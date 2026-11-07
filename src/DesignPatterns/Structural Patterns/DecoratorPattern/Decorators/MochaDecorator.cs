using DecoratorPattern.Components;

namespace DecoratorPattern.Decorators
{
    public class MochaDecorator : Beverage
    {
        private Beverage beverage;

        public MochaDecorator(Beverage beverage)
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