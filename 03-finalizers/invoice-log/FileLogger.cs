namespace InvoiceLog;

/// <summary>
/// Writes log lines to a text file and cleans up after itself.
///
/// The class owns the file, so the class is responsible for closing it:
///   - Dispose() closes the file at the moment the caller is done with it,
///     and tells the garbage collector that the finalizer is not needed.
///   - The finalizer is only a safety net for the case where nobody called
///     Dispose. You cannot call it yourself, and the garbage collector decides
///     when (or whether) it runs.
/// </summary>
public class FileLogger : IDisposable
{
    private readonly StreamWriter _streamWriter;
    private bool _closed;

    public FileLogger(string filePath)
    {
        // append: true means an existing log file is added to, not overwritten.
        _streamWriter = new StreamWriter(filePath, true);
    }

    public void WriteLog(string message)
    {
        _streamWriter.WriteLine(message);

        // StreamWriter buffers in memory. Flush pushes the buffered text to the
        // file, so a crash before Close does not lose the line.
        _streamWriter.Flush();
    }

    /// <summary>
    /// Closes the file now. SuppressFinalize says: this object has already
    /// cleaned up, so the finalizer does not need to run.
    /// </summary>
    public void Dispose()
    {
        if (_closed)
            return;

        _streamWriter.Close();
        GC.SuppressFinalize(this);
        _closed = true;
    }

    /// <summary>
    /// Safety net: runs if the object is collected without Dispose being called.
    /// </summary>
    ~FileLogger()
    {
        if (!_closed)
            _streamWriter.Close();
    }
}
