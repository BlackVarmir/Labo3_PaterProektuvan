namespace BehavioralPatterns.Behavioral.Iterator;

public class BookShelf : IBookCollection
{
    private readonly List<Book> _books = new();
    public void Add(Book book) => _books.Add(book);
    public int Count => _books.Count;
    public Book Get(int index) => _books[index];

    public IIterator<Book> CreateIterator()        => new ForwardIterator(this);
    public IIterator<Book> CreateReverseIterator() => new ReverseIterator(this);

    private class ForwardIterator : IIterator<Book>
    {
        private readonly BookShelf _shelf;
        private int _pos;
        public ForwardIterator(BookShelf shelf) => _shelf = shelf;
        public bool HasNext() => _pos < _shelf.Count;
        public Book Next() => _shelf.Get(_pos++);
    }

    private class ReverseIterator : IIterator<Book>
    {
        private readonly BookShelf _shelf;
        private int _pos;
        public ReverseIterator(BookShelf shelf) { _shelf = shelf; _pos = shelf.Count - 1; }
        public bool HasNext() => _pos >= 0;
        public Book Next() => _shelf.Get(_pos--);
    }
}
