namespace BehavioralPatterns.Behavioral.Visitor;

public interface IDocumentVisitor
{
    void Visit(Heading heading);
    void Visit(Paragraph paragraph);
    void Visit(Hyperlink hyperlink);
}

public interface IDocumentElement
{
    void Accept(IDocumentVisitor visitor);
}
