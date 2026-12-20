namespace LibrarySystem;

/// <summary>
/// Entry point: builds a small library, wires the notification, and prints a
/// few reports. This is the only place that knows about all the classes
/// together; the classes themselves do not know about each other more than they
/// need to.
/// </summary>
public class Program
{
    static void Main(string[] args)
    {
        Library library = new Library();
        NotificationService notificationService = new NotificationService();

        // Subscribe to the event. From now on, every AddBook raises BookAdded
        // and this method is called. Nothing else in Library changes.
        library.BookAdded += notificationService.OnBookAdded;

        Book book1 = new Book("Clean Code", "Robert Martin", "9780000001");
        Book book2 = new Book("The Pragmatic Programmer", "Andrew Hunt", "9780000002");
        Book book3 = new Book("Clean Code++", "Robert Martin", "9780000003");

        Member member = new Member("Youssef", "M001");

        library.AddBook(book1);
        library.AddBook(book2);
        library.AddBook(book3);

        library.AddMember(member);

        // The same method produces different reports: the filter is a Func
        // passed in by the caller.
        library.ReportBooks("Robert Martin Books", e => e.Author == "Robert Martin");
        library.ReportBooks("Available Books", e => e.IsAvailable);
        library.ReportBooks("Mostafa Said", e => e.Author == "Mostafa Said");
    }
}
