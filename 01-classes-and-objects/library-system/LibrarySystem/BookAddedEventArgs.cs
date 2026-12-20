namespace LibrarySystem;

/// <summary>
/// The information an event subscriber receives when a book is added.
///
/// EventArgs is the base class .NET expects for event data, and the generic
/// EventHandler&lt;T&gt; used in Library is built around it. Wrapping the book in
/// its own type means the event can gain more details later (who added it,
/// when) without changing the subscriber's method signature.
/// </summary>
public class BookAddedEventArgs : EventArgs
{
    public Book Book { get; }

    public BookAddedEventArgs(Book book)
    {
        Book = book;
    }
}
