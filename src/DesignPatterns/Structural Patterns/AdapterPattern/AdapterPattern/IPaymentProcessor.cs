namespace AdapterPattern;

public interface IPaymentProcessor
{
    bool Pay(decimal dollars);
}
