namespace BehavioralPatterns.Behavioral.Strategy;

public class ShoppingCart
{
    private readonly List<decimal> _items = new();
    public void AddItem(decimal price) => _items.Add(price);

    public void Checkout(IPaymentStrategy strategy)
    {
        var total = _items.Sum();
        Console.WriteLine($"  До сплати: {total:C}");
        strategy.Pay(total);
    }
}
