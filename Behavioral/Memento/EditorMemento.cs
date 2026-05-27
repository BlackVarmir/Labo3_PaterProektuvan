namespace BehavioralPatterns.Behavioral.Memento;

// Memento — незмінний "знімок" стану, доступний лише для читання.
public sealed class EditorMemento
{
    public string Content { get; }
    public DateTime CreatedAt { get; }

    public EditorMemento(string content)
    {
        Content = content;
        CreatedAt = DateTime.Now;
    }
}
