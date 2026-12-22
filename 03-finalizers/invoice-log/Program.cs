namespace InvoiceLog;

public class Program
{
    static void Main(string[] args)
    {
        // Dispose is called automatically at the end of the using block.
        using (FileLogger logger = new FileLogger("log.txt"))
        {
            logger.WriteLog("This is a test log message.");
        }

        // No using: Dispose is never called, so the file stays open until the
        // garbage collector runs the finalizer. The moment is not guaranteed.
        FileLogger logger2 = new FileLogger("log.txt");
        logger2.WriteLog("This is another test log message.");
    }
}
