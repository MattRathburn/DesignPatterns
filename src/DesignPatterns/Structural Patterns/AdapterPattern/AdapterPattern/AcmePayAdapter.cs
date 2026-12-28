using AcmePay;

namespace AdapterPattern;

public class AcmePayAdapter : IPaymentProcessor
{
    private const int Approved = 0;

    private readonly AcmePayClient _client;

    public AcmePayAdapter(AcmePayClient client)
    {
        _client = client;
    }

    public bool Pay(decimal dollars)
    {
        // Translate the request: dollars become cents, and AcmePay also needs a currency
        int cents = (int)(dollars * 100m);
        int statusCode = _client.MakeCharge("USD", cents);

        // Translate the response: a status code becomes true or false
        return statusCode == Approved;
    }
}
