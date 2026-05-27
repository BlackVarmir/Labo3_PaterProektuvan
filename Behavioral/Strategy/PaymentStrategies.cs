namespace BehavioralPatterns.Behavioral.Strategy;

public class CreditCardPayment : IPaymentStrategy
{
    private readonly string _cardNumber;
    public CreditCardPayment(string cardNumber) => _cardNumber = cardNumber;
    public void Pay(decimal amount)
        => Console.WriteLine($"  Сплачено {amount:C} карткою ****{_cardNumber[^4..]}");
}

public class PayPalPayment : IPaymentStrategy
{
    private readonly string _email;
    public PayPalPayment(string email) => _email = email;
    public void Pay(decimal amount)
        => Console.WriteLine($"  Сплачено {amount:C} через PayPal ({_email})");
}

public class CryptoPayment : IPaymentStrategy
{
    private readonly string _wallet;
    public CryptoPayment(string wallet) => _wallet = wallet;
    public void Pay(decimal amount)
        => Console.WriteLine($"  Сплачено {amount:C} крипто-переказом на {_wallet[..6]}…");
}
