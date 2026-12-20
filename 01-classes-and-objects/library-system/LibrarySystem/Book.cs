namespace LibrarySystem;

public class Book
{
    private string _title;
    private string _author;
    private string _isbn;

    public string Title
    {
        get => _title; private set
        {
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

    public bool IsAvailable { get; private set; }

    public Book(string title, string author, string isbn)
    {
        Title = title;
        Author = author;
        Isbn = isbn;
        IsAvailable = true;
    }

    public void Borrow()
    {
        if (!IsAvailable)
        {
            throw new InvalidOperationException("Book is not available for borrowing.");
        }

        IsAvailable = false;
    }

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
