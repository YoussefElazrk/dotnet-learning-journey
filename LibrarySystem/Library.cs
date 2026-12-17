namespace LibrarySystem;

public class Library
{
    public delegate void BookAddedEventHandler(object sender, Book book);
    public event BookAddedEventHandler? BookAdded;
    private List<Book> _books = new List<Book>();

    private List<Member> _members = new List<Member>();

    public IReadOnlyList<Book> Books => _books;

    public IReadOnlyList<Member> Members => _members;

    public Book this[int index]
    {
        get => _books[index];
    }

    public Book? this[string title]
    {
        get => _books.FirstOrDefault(b => string.Equals(b.Title, title, StringComparison.OrdinalIgnoreCase));
    }

    public void AddBook(Book book)
    {
        if (book == null)
        {
            throw new ArgumentNullException(nameof(book), "Book cannot be null.");
        }

        if (_books.Any(b => b.Isbn == book.Isbn))
        {
            throw new InvalidOperationException("A book with the same ISBN already exists in the library.");
        }

        _books.Add(book);
        BookAdded?.Invoke(this, book);

    }

    public void AddMember(Member member)
    {
        if (member == null)
        {
            throw new ArgumentNullException(nameof(member), "Member cannot be null.");
        }

        if (_members.Any(m => m.Membership == member.Membership))
        {
            throw new InvalidOperationException("A member with the same membership already exists in the library.");
        }

        _members.Add(member);
    }

    public IReadOnlyList<Book> SearchByTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return new List<Book>();
        }
        return _books.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public IReadOnlyList<Book> SearchByAuthor(string author)
    {
        if (string.IsNullOrWhiteSpace(author))
        {
            return new List<Book>();
        }
        return _books.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public bool BorrowBook(string membership, string isbn)
    {
        var book = _books.FirstOrDefault(b => b.Isbn == isbn);
        if (book is null)
        {
            return false;
        }

        var member = _members.FirstOrDefault(m => m.Membership == membership);
        if (member is null)
        {
            return false;
        }

        return member.BorrowBook(book);
    }

    public void ReportBooks(string title, Func<Book, bool> filter)
    {

        Console.WriteLine($"{title}: \n");
        bool hasBooks = false;

        foreach (var book in _books.Where(filter))
        {
            Console.WriteLine(book.GetDetails());
            hasBooks = true;
        }
        if (!hasBooks)
        {
            Console.WriteLine("There are no results.");
        }
        Console.WriteLine("___________________________");
    }
}
