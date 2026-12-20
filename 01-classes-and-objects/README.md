# 01 — Classes, encapsulation, indexers, delegates, events

The first project of the journey, and the one that grew the most.

## Project: library-system

A console library management app: books, members, borrowing and returning,
search, and a report.

| Topic | Where it lives |
| --- | --- |
| Classes and objects, delegation between them | `LibrarySystem/Book.cs`, `Member.cs`, `Library.cs` |
| Encapsulation: private setters, validation, read-only collections | `LibrarySystem/Library.cs` |
| Indexers (by position and by title) | `LibrarySystem/Library.cs` |
| Delegates and `Func` | `LibrarySystem/Library.cs` |
| Events and `EventHandler<T>` | `LibrarySystem/BookAddedEventArgs.cs`, `NotificationService.cs` |

## Run it

```
dotnet run --project 01-classes-and-objects/library-system/LibrarySystem
```

The project keeps its own README with the full feature list and its git history:
it was a separate repository before this one and was merged in with
`git subtree`, so the commits are still there.
