namespace LibrarySystem;

public class NotificationService
{
    public void OnBookAdded(object sender, Book book)
    {
        Console.WriteLine($"Notification: A new book titled '{book.Title}' has been added to the library.");
    }
}
