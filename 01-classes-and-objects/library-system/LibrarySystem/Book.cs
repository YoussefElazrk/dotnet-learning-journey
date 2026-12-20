namespace LibrarySystem;

/// <summary>
/// One book in the library.
///
/// The class protects its own data: every property is read-only from the
/// outside (private set) and validates its value before accepting it. Nothing
/// else in the program can put a book into an invalid state, because the only
/// way in is the constructor, and the constructor goes through the setters.
/// </summary>
public class Book
{
    // Backing fields. The properties below expose them safely.
    private string _title;
    private string _author;
    private string _isbn;

    public string Title
    {
        get => _title; private set
        {
            // Guard clause: reject bad input at the door instead of checking
            // it again everywhere the title is used.
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Title cannot be empty.");
            }
            _title = value;
        }
    }

    public string Author
    {
        get => _author; private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Author cannot be empty.");
            }
            _author = value;
        }
    }

    public string Isbn
    {
        get => _isbn; private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("ISBN cannot be empty.");
            }
            _isbn = value;
        }
    }

    // Availability can only change through Borrow() and Return(), never by
    // assignment from outside. That keeps the rule in one place.
    public bool IsAvailable { get; private set; }

    public Book(string title, string author, string isbn)
    {
        // Assigning through the properties is what makes the validation run.
        Title = title;
        Author = author;
        Isbn = isbn;
        IsAvailable = true;
    }

    /// <summary>
    /// Marks the book as taken. Throws instead of returning false, because a
    /// caller asking to borrow an unavailable book has a logic error, not a
    /// normal outcome to ignore.
    /// </summary>
    public void Borrow()
    {
        if (!IsAvailable)
        {
            throw new InvalidOperationException("Book is not available for borrowing.");
        }

        IsAvailable = false;
    }

    /// <summary>
    /// Marks the book as available again. Returning a book that is not
    /// borrowed is a logic error, so it throws.
    /// </summary>
    public void Return()
    {
        if (IsAvailable)
        {
            throw new InvalidOperationException("Book is not currently borrowed.");
        }

        IsAvailable = true;
    }

    public string AvailabilityStatus()
    {
        return IsAvailable ? "Available" : "Not Available";
    }

    public string GetDetails()
    {
        return $"Title: {Title}, Author: {Author}, ISBN: {Isbn}, Available: {AvailabilityStatus()}";
    }
}
