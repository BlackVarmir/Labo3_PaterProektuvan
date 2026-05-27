namespace BehavioralPatterns.Behavioral.Memento;

// Originator — створює та відновлює мементо.
public class TextEditor
{
    private string _content = string.Empty;

    public void Type(string words)
    {
        _content += words;
        Console.WriteLine($"  Введено: «{words}»  | поточний текст: «{_content}»");
    }

    public EditorMemento Save() => new(_content);

    public void Restore(EditorMemento memento)
    {
        _content = memento.Content;
        Console.WriteLine($"  Відновлено стан: «{_content}»");
    }

    public string Content => _content;
}
