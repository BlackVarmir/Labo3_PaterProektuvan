namespace BehavioralPatterns.Behavioral.Mediator;

public interface IChatMediator
{
    void Register(ChatUser user);
    void Send(string message, ChatUser from);
}
