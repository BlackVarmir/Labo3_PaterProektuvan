namespace BehavioralPatterns.Behavioral.Iterator;

// Власний інтерфейс ітератора (не System.Collections.IEnumerator),
// щоб явно показати патерн.
public interface IIterator<T>
{
    bool HasNext();
    T Next();
}

public interface IBookCollection
{
    IIterator<Book> CreateIterator();
    IIterator<Book> CreateReverseIterator();
}
