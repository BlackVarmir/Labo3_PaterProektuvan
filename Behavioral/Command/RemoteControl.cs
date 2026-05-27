namespace BehavioralPatterns.Behavioral.Command;

// Invoker — викликає команди, нічого не знаючи про їх внутрішню роботу.
public class RemoteControl
{
    private readonly ICommand[] _slots = new ICommand[5];
    private ICommand _lastCommand = new NoCommand();

    public RemoteControl()
    {
        for (int i = 0; i < _slots.Length; i++) _slots[i] = new NoCommand();
    }

    public void SetCommand(int slot, ICommand command) => _slots[slot] = command;

    public void PressButton(int slot)
    {
        _slots[slot].Execute();
        _lastCommand = _slots[slot];
    }

    public void PressUndo()
    {
        Console.WriteLine("  (Undo останньої дії)");
        _lastCommand.Undo();
    }
}
