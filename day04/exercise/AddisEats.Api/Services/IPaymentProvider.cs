namespace AddisEats.Api.Services;

public interface IPaymentProvider
{
    string Name { get; }
    bool Charge(string phone, decimal amountEtb);
}

public class TeleBirrProvider : IPaymentProvider
{
    public string Name => "TeleBirr";
    public bool Charge(string phone, decimal amountEtb) => true;
}

public class CbeBirrProvider : IPaymentProvider
{
    public string Name => "CBE Birr";
    public bool Charge(string phone, decimal amountEtb) => true;
}
