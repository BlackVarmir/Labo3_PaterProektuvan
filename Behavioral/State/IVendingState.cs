namespace BehavioralPatterns.Behavioral.State;

public interface IVendingState
{
    void InsertCoin();
    void EjectCoin();
    void SelectProduct();
    void Dispense();
}
