namespace LibrarySystem;

public class Program
{
    static void Main(string[] args)
    {
        Library library = new Library();

        Book book1 = new Book("Clean Code", "Robert Martin", "9780000001");
        Book book3 = new Book("Clean Code++", "Robert Martin", "9780000003");

        Book book2 = new Book("The Pragmatic Programmer", "Andrew Hunt", "9780000002");

        Member member = new Member("Youssef", "M001");

        library.AddBook(book1);
        library.AddBook(book2);
        library.AddBook(book3);

        library.AddMember(member);

        library.ReportBooks("Robert Martin Books", e => e.Author == "Robert Martin");
        library.ReportBooks("Available Books", e => e.IsAvailable);
        library.ReportBooks("Mostafa Said", e => e.Author == "Mostafa Said");
    }
}
