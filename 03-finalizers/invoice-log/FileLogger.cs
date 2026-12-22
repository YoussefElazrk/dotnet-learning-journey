namespace InvoiceLog;

/// <summary>
/// Writes log lines to a text file and cleans up after itself.
///
/// This is the standard dispose pattern that .NET libraries use:
///
///   Dispose()   -> Dispose(true)  + GC.SuppressFinalize(this)
///   finalizer   -> Dispose(false)
///   Dispose(bool disposing) does the cleanup once, so nothing is duplicated.
///
/// "disposing" answers one question: is this cleanup happening because the
/// caller finished with the object (true), or because the garbage collector
/// found the object abandoned (false)?
/// </summary>
public class FileLogger : IDisposable
{
    private readonly StreamWriter _streamWriter;
    private bool _disposed;

    public FileLogger(string filePath)
    {
        // append: true means an existing log file is added to, not overwritten.
        _streamWriter = new StreamWriter(filePath, true);
    }

    public void WriteLog(string message)
    {
        // Writing to a closed file would throw an unclear exception, so we fail
        // with a clear one instead.
        if (_disposed)
            throw new ObjectDisposedException(nameof(FileLogger));

        _streamWriter.WriteLine(message);

        // StreamWriter buffers in memory. Flush pushes the text to the file, so
        // a crash before Close does not lose the line.
        _streamWriter.Flush();
    }

    /// <summary>
    /// Called by the caller, or automatically at the end of a using block.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Safety net: runs only if the object is collected without Dispose.
    /// You cannot call it yourself and you cannot choose when it runs.
    /// </summary>
    ~FileLogger()
    {
        Dispose(false);
    }

    /// <summary>
    /// The only place where cleanup happens.
    /// </summary>
    protected virtual void Dispose(bool disposing)
    {
        // Second call does nothing: the object is already cleaned.
        if (_disposed)
            return;

        if (disposing)
        {
            // Other managed objects are still alive here, so closing them is
            // safe. From the finalizer this block is skipped, because those
            // objects may already have been finalized.
            _streamWriter.Dispose();
        }

        _disposed = true;
    }
}
