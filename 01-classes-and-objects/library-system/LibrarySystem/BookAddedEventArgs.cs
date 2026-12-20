namespace LibrarySystem;

public class BookAddedEventArgs : EventArgs
{
    public Book Book { get; }
    public BookAddedEventArgs(Book book)
    {
        Book = book;
    }
}

