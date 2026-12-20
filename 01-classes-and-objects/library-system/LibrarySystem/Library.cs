namespace LibrarySystem;

/// <summary>
/// The library itself: it holds the books and the members, and it exposes the
/// operations a librarian needs. It does not contain book rules or member
/// rules; it delegates to those classes.
/// </summary>
public class Library
{
    /// <summary>
    /// Event raised after a book is added. Anyone who subscribes (for example
    /// NotificationService) gets told about it without the Library knowing who
    /// they are. The "?" means nobody has to be listening.
    /// </summary>
    public event EventHandler<BookAddedEventArgs>? BookAdded;

    private List<Book> _books = new List<Book>();

    private List<Member> _members = new List<Member>();

    // Read-only views: the lists themselves stay private.
    public IReadOnlyList<Book> Books => _books;

    public IReadOnlyList<Member> Members => _members;

    /// <summary>
    /// Indexer by position: library[0] returns the first book. An indexer lets
    /// an object be used with square brackets, like an array.
    /// </summary>
    public Book this[int index]
    {
        get => _books[index];
    }

    /// <summary>
    /// Indexer by title: library["Clean Code"] returns the book with that
    /// title, or null when there is none. The comparison ignores letter case so
    /// the caller does not have to match it exactly.
    /// </summary>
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

        // Business rule: two copies cannot share an ISBN.
        if (_books.Any(b => b.Isbn == book.Isbn))
        {
            throw new InvalidOperationException("A book with the same ISBN already exists in the library.");
        }

        _books.Add(book);

        // Raise the event after the change is done, so a subscriber that reads
        // the library sees the new book already in place.
        BookAdded?.Invoke(this, new BookAddedEventArgs(book));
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
        // An empty search returns nothing instead of every book: that is the
        // more useful behaviour for a caller.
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

    /// <summary>
    /// Finds the book and the member, then lets the member do the borrowing.
    /// The library does not decide whether borrowing is allowed; that rule
    /// lives in Member and Book.
    /// </summary>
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

    /// <summary>
    /// Prints a report of the books that match a filter.
    ///
    /// The filter is a Func: a method passed in as a value. The library does
    /// not know what the caller wants to filter on, so the same method can
    /// print "books by this author", "available books", and anything else the
    /// caller writes, without changing this class.
    /// </summary>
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
