namespace BehavioralPatterns.Behavioral.ChainOfResponsibility;

public abstract class SupportHandler
{
    private SupportHandler? _next;
    protected abstract RequestLevel MaxLevel { get; }
    protected abstract string Role { get; }

    public SupportHandler SetNext(SupportHandler next)
    {
        _next = next;
        return next;
    }

    public void Handle(SupportRequest request)
    {
        if ((int)request.Level <= (int)MaxLevel)
            Console.WriteLine($"  [{Role}] вирішив: «{request.Description}»");
        else if (_next is not null)
            _next.Handle(request);
        else
            Console.WriteLine($"  [!] Ніхто не зміг обробити: «{request.Description}»");
    }
}

public class JuniorSupport : SupportHandler
{
    protected override RequestLevel MaxLevel => RequestLevel.Trivial;
    protected override string Role => "Junior";
}

public class MidSupport : SupportHandler
{
    protected override RequestLevel MaxLevel => RequestLevel.Standard;
    protected override string Role => "Middle";
}

public class SeniorSupport : SupportHandler
{
    protected override RequestLevel MaxLevel => RequestLevel.Complex;
    protected override string Role => "Senior";
}

public class ManagerSupport : SupportHandler
{
    protected override RequestLevel MaxLevel => RequestLevel.Critical;
    protected override string Role => "Manager";
}
