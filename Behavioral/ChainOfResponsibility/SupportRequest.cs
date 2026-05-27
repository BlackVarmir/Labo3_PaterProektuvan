namespace BehavioralPatterns.Behavioral.ChainOfResponsibility;

public enum RequestLevel { Trivial = 1, Standard = 2, Complex = 3, Critical = 4 }

public class SupportRequest
{
    public string Description { get; }
    public RequestLevel Level { get; }
    public SupportRequest(string description, RequestLevel level)
    {
        Description = description;
        Level = level;
    }
}
