namespace LibrarySystem;

public class NotificationService
{
    public void OnBookAdded(object? sender, BookAddedEventArgs e)
    {
        Console.WriteLine($"Notification: A new book titled '{e.Book.Title}' has been added to the library.");
    }
}
