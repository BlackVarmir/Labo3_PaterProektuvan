namespace BehavioralPatterns.Behavioral.Visitor;

// Експорт у HTML — одна операція над усіма типами елементів.
public class HtmlExportVisitor : IDocumentVisitor
{
    public void Visit(Heading h)   => Console.WriteLine($"  <h{h.Level}>{h.Text}</h{h.Level}>");
    public void Visit(Paragraph p) => Console.WriteLine($"  <p>{p.Text}</p>");
    public void Visit(Hyperlink l) => Console.WriteLine($"  <a href=\"{l.Url}\">{l.Text}</a>");
}

// Експорт у простий текст — інша операція над тими самими елементами.
public class PlainTextVisitor : IDocumentVisitor
{
    public void Visit(Heading h)   => Console.WriteLine($"  {new string('#', h.Level)} {h.Text}");
    public void Visit(Paragraph p) => Console.WriteLine($"  {p.Text}");
    public void Visit(Hyperlink l) => Console.WriteLine($"  {l.Text} [{l.Url}]");
}
