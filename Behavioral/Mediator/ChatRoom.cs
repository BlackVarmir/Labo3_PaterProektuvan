namespace BehavioralPatterns.Behavioral.Mediator;

public class ChatRoom : IChatMediator
{
    private readonly List<ChatUser> _users = new();

    public void Register(ChatUser user)
    {
        if (!_users.Contains(user)) _users.Add(user);
    }

    public void Send(string message, ChatUser from)
    {
        foreach (var u in _users)
            if (u != from) u.Receive(message, from);
    }
}
