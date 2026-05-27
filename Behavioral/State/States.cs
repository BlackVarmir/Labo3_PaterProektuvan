namespace BehavioralPatterns.Behavioral.State;

public class NoCoinState : IVendingState
{
    private readonly VendingMachine _m;
    public NoCoinState(VendingMachine m) => _m = m;
    public void InsertCoin()    { Console.WriteLine("  Монета прийнята"); _m.SetState(_m.HasCoinState); }
    public void EjectCoin()     => Console.WriteLine("  Монети не було");
    public void SelectProduct() => Console.WriteLine("  Спочатку вкиньте монету");
    public void Dispense()      => Console.WriteLine("  Потрібно сплатити");
}

public class HasCoinState : IVendingState
{
    private readonly VendingMachine _m;
    public HasCoinState(VendingMachine m) => _m = m;
    public void InsertCoin()    => Console.WriteLine("  Монета вже вкинута");
    public void EjectCoin()     { Console.WriteLine("  Монета повернена"); _m.SetState(_m.NoCoinState); }
    public void SelectProduct() { Console.WriteLine("  Обрано товар"); _m.SetState(_m.SoldState); _m.Dispense(); }
    public void Dispense()      => Console.WriteLine("  Спочатку оберіть товар");
}

public class SoldState : IVendingState
{
    private readonly VendingMachine _m;
    public SoldState(VendingMachine m) => _m = m;
    public void InsertCoin()    => Console.WriteLine("  Зачекайте, видаємо попередній товар");
    public void EjectCoin()     => Console.WriteLine("  Вже надто пізно — товар видається");
    public void SelectProduct() => Console.WriteLine("  Вже обрано");
    public void Dispense()
    {
        _m.ReleaseProduct();
        _m.SetState(_m.Count > 0 ? _m.NoCoinState : _m.SoldOutState);
    }
}

public class SoldOutState : IVendingState
{
    private readonly VendingMachine _m;
    public SoldOutState(VendingMachine m) => _m = m;
    public void InsertCoin()    => Console.WriteLine("  Товар закінчився — поверніть монету");
    public void EjectCoin()     => Console.WriteLine("  Монет не вкидали");
    public void SelectProduct() => Console.WriteLine("  Товару немає");
    public void Dispense()      => Console.WriteLine("  Немає що видавати");
}
