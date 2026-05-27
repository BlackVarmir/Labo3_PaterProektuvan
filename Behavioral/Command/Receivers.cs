namespace BehavioralPatterns.Behavioral.Command;

// Receiver — об'єкти, які знають, як виконати реальну роботу.
public class Light
{
    private readonly string _location;
    public Light(string location) => _location = location;
    public void On()  => Console.WriteLine($"  Світло в «{_location}» — УВІМКНЕНО");
    public void Off() => Console.WriteLine($"  Світло в «{_location}» — вимкнено");
}

public class Television
{
    public void On()  => Console.WriteLine("  Телевізор увімкнено");
    public void Off() => Console.WriteLine("  Телевізор вимкнено");
}
