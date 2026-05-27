namespace BehavioralPatterns.Behavioral.Mediator;

public class ChatUser
{
    public string Name { get; }
    private readonly IChatMediator _mediator;

    public ChatUser(string name, IChatMediator mediator)
    {
        Name = name;
        _mediator = mediator;
        _mediator.Register(this);
    }

    public void Send(string message)
    {
        Console.WriteLine($"  [{Name}] надсилає: «{message}»");
        _mediator.Send(message, this);
    }

    public void Receive(string message, ChatUser from)
        => Console.WriteLine($"     → [{Name}] отримав від {from.Name}: «{message}»");
}
