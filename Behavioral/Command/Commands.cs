namespace BehavioralPatterns.Behavioral.Command;

public class LightOnCommand : ICommand
{
    private readonly Light _light;
    public LightOnCommand(Light light) => _light = light;
    public void Execute() => _light.On();
    public void Undo()    => _light.Off();
}

public class LightOffCommand : ICommand
{
    private readonly Light _light;
    public LightOffCommand(Light light) => _light = light;
    public void Execute() => _light.Off();
    public void Undo()    => _light.On();
}

public class TvOnCommand : ICommand
{
    private readonly Television _tv;
    public TvOnCommand(Television tv) => _tv = tv;
    public void Execute() => _tv.On();
    public void Undo()    => _tv.Off();
}

// "No-op" команда для порожніх слотів — звичний прийом
public class NoCommand : ICommand
{
    public void Execute() { /* нічого */ }
    public void Undo()    { /* нічого */ }
}
