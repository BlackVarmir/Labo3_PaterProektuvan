namespace BehavioralPatterns.Behavioral.Visitor;

public class Heading : IDocumentElement
{
    public string Text { get; }
    public int Level { get; }
    public Heading(string text, int level) { Text = text; Level = level; }
    public void Accept(IDocumentVisitor v) => v.Visit(this);
}

public class Paragraph : IDocumentElement
{
    public string Text { get; }
    public Paragraph(string text) => Text = text;
    public void Accept(IDocumentVisitor v) => v.Visit(this);
}

public class Hyperlink : IDocumentElement
{
    public string Text { get; }
    public string Url { get; }
    public Hyperlink(string text, string url) { Text = text; Url = url; }
    public void Accept(IDocumentVisitor v) => v.Visit(this);
}
