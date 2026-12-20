namespace LibrarySystem;

/// <summary>
/// Reacts to library events. It knows nothing about Library's internals: it
/// only receives what the event hands it.
///
/// Keeping this in its own class means the notification can be swapped, tested
/// or removed without touching Library.
/// </summary>
public class NotificationService
{
    /// <summary>
    /// Handler signature required by EventHandler: the sender of the event, and
    /// the event data. The sender is unused here, which is why it is written as
    /// object? instead of a specific type.
    /// </summary>
    public void OnBookAdded(object? sender, BookAddedEventArgs e)
    {
        Console.WriteLine($"Notification: A new book titled '{e.Book.Title}' has been added to the library.");
    }
}
