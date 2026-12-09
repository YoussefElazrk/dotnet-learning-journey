namespace LibrarySystem;

public class Program
{
    static void Main(string[] args)
    {
        Library library = new Library();

        Book book1 = new Book("Clean Code", "Robert Martin", "9780000001");
        Book book2 = new Book("The Pragmatic Programmer", "Andrew Hunt", "9780000002");

        Member member = new Member("Youssef", "M001");

        library.AddBook(book1);
        library.AddBook(book2);
        library.AddMember(member);

        var results = library.SearchByTitle("clean");
        Console.WriteLine(results.Count);

        bool firstTry = library.BorrowBook("M001", "9780000001");
        Console.WriteLine(firstTry);

        bool secondTry = library.BorrowBook("M001", "9780000001");
        Console.WriteLine(secondTry);
    }
}
