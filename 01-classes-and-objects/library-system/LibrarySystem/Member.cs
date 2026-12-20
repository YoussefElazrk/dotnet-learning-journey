namespace LibrarySystem;

/// <summary>
/// A library member and the books they currently hold.
///
/// The member owns the borrowing rule (three books maximum) and the book owns
/// the rule that a book can only be with one person. Member.BorrowBook asks the
/// book to borrow itself, instead of changing the book's state directly: each
/// class protects its own rules.
/// </summary>
public class Member
{
    private const int MaxBorrowedBooks = 3;

    private string _name;
    private string _membership;

    // The real list stays private; the public property below exposes it as
    // read-only so callers cannot add or remove books behind our back.
    private List<Book> _borrowedBooks = new List<Book>();

    public string Name
    {
        get => _name; private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Name cannot be empty.");
            }
            _name = value;
        }
    }

    public string Membership
    {
        get => _membership; private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Membership cannot be empty.");
            }
            _membership = value;
        }
    }

    // IReadOnlyList is a view, not a copy: callers can read and loop over it
    // but cannot call Add or Remove on it.
    public IReadOnlyList<Book> BorrowedBooks => _borrowedBooks;

    public Member(string name, string membership)
    {
        Name = name;
        Membership = membership;
    }

    /// <summary>
    /// Returns false when the member cannot borrow: they already hold the
    /// maximum, or the book is taken. Those are normal outcomes of a user
    /// action, so they are reported rather than thrown.
    /// </summary>
    public bool BorrowBook(Book book)
    {
        if (_borrowedBooks.Count >= MaxBorrowedBooks)
        {
            return false;
        }

        if (!book.IsAvailable)
        {
            return false;
        }

        // Delegation: the member does not decide that the book is borrowed,
        // the book does. The member just records it.
        book.Borrow();
        _borrowedBooks.Add(book);
        return true;
    }

    public void ReturnBook(Book book)
    {
        // Returning a book this member never borrowed is a logic error.
        if (!_borrowedBooks.Contains(book))
        {
            throw new InvalidOperationException("Cannot return a book that was not borrowed.");
        }

        book.Return();

        _borrowedBooks.Remove(book);
    }
}
