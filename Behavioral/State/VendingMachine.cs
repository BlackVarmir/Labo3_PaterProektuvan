namespace BehavioralPatterns.Behavioral.State;

// Context — делегує всю поведінку поточному стану.
public class VendingMachine
{
    public IVendingState NoCoinState { get; }
    public IVendingState HasCoinState { get; }
    public IVendingState SoldState { get; }
    public IVendingState SoldOutState { get; }

    private IVendingState _current;
    public int Count { get; private set; }

    public VendingMachine(int initialCount)
    {
        NoCoinState  = new NoCoinState(this);
        HasCoinState = new HasCoinState(this);
        SoldState    = new SoldState(this);
        SoldOutState = new SoldOutState(this);

        Count = initialCount;
        _current = Count > 0 ? NoCoinState : SoldOutState;
    }

    public void SetState(IVendingState state) => _current = state;
    public void ReleaseProduct()
    {
        if (Count > 0) { Count--; Console.WriteLine($"  Видано товар. Залишилось: {Count}"); }
    }

    public void InsertCoin()     => _current.InsertCoin();
    public void EjectCoin()      => _current.EjectCoin();
    public void SelectProduct()  => _current.SelectProduct();
    public void Dispense()       => _current.Dispense();
}
