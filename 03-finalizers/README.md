# 03 — Finalizers, Dispose and `using`

What happens to the things a class holds that are not plain memory: a file, a
connection, a handle from the operating system.

## Project: InvoiceLog

A small console app whose only job is the `FileLogger` type.

| Requirement | Where it lives |
| --- | --- |
| Open a file when the logger is created | `FileLogger` constructor |
| Write a line to the file | `FileLogger.WriteLog` |
| Close the file when the caller is done | `FileLogger.Dispose` -> `Dispose(true)` |
| Do not run the finalizer when Dispose already ran | `GC.SuppressFinalize(this)` |
| Close the file even if nobody called Dispose | `~FileLogger()` -> `Dispose(false)` |
| Keep the cleanup code in one place | `Dispose(bool disposing)` |

## Run it

```
dotnet run --project 03-finalizers/invoice-log
```

The file `log.txt` is written next to the executable, not next to the source
file: `03-finalizers/invoice-log/bin/Debug/net10.0/log.txt`.

## The takeaways

- Memory is cleaned by the garbage collector, but a file handle is not memory.
  It has to be closed explicitly.
- `using` is not new syntax to learn here: it simply calls `Dispose` at the end
  of the block, even if an exception is thrown inside it.
- A finalizer is a safety net, not a plan. You cannot call it, you do not know
  when it runs, and an object with a finalizer survives an extra collection.
- If a class owns a resource, it closes it. If the resource is handed to it by
  the caller, the caller closes it.

## Why the code looks like this

`Dispose` and the finalizer both call `Dispose(bool disposing)`, so the cleanup
code exists once. The `bool` answers one question: is this happening because the
caller finished with the object, or because the garbage collector found it
abandoned?

- `true` came from `Dispose`: other managed objects are still alive, so closing
  them is safe.
- `false` came from the finalizer: other managed objects may already be
  finalized, so only the resource this class owns is touched.
