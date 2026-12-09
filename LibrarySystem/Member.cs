namespace LibrarySystem;

public class Member
{
    private const int MaxBorrowedBooks = 3;

    private string _name;

    private string _membership;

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

    public IReadOnlyList<Book> BorrowedBooks => _borrowedBooks;

    public Member(string name, string membership)
    {
        Name = name;
        Membership = membership;
    }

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

        book.Borrow();
        _borrowedBooks.Add(book);
        return true;
    }

    public void ReturnBook(Book book)
    {
        if (!_borrowedBooks.Contains(book))
        {
            throw new InvalidOperationException("Cannot return a book that was not borrowed.");
        }

        book.Return();

        _borrowedBooks.Remove(book);
    }
}
