namespace BehavioralPatterns.Behavioral.Memento;

// Caretaker — зберігає мементо, але не зазирає в їх вміст.
public class History
{
    private readonly Stack<EditorMemento> _snapshots = new();
    private readonly TextEditor _editor;

    public History(TextEditor editor) => _editor = editor;

    public void Backup()
    {
        _snapshots.Push(_editor.Save());
        Console.WriteLine($"  [History] збережено знімок (всього: {_snapshots.Count})");
    }

    public void Undo()
    {
        if (_snapshots.Count == 0) { Console.WriteLine("  [History] немає чого відкочувати"); return; }
        _editor.Restore(_snapshots.Pop());
    }
}
