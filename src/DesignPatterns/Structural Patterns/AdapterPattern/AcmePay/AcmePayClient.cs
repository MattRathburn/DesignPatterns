namespace AcmePay;

// Pretend this came from a vendor's package, so its code can't be changed
public class AcmePayClient
{
    // Returns 0 when the charge is approved, or 51 when it is declined
    public int MakeCharge(string currencyCode, int amountInCents)
    {
        Console.WriteLine($"AcmePay: charging {amountInCents} cents in {currencyCode}");
        return amountInCents <= 50000 ? 0 : 51;
    }
}
