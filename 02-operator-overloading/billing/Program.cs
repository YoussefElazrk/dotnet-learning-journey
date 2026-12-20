namespace Billing;

internal class Program
{
    static void Main(string[] args)
    {
        Money money = new Money(100.50m, "USD");
        Console.WriteLine(money);

        Money money2 = new Money(300.70m, "EGP");
        Console.WriteLine(money2);

        Money money3 = new Money(200m, "USD");

        // Uses the overloaded + operator defined in Money.
        Money total1 = money + money3;
        Console.WriteLine(total1);

        // Mixing currencies is not allowed, so this throws and we catch it.
        // Catching here keeps the program alive instead of crashing with an
        // unhandled exception.
        try
        {
            Money total2 = money + money2;
            Console.WriteLine(total2);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
