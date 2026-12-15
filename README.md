# Library System

A console library management system in C#.

## Features

- Add books and members
- Search books by title or author
- Borrow and return books
- Limit each member to 3 borrowed books
- Filtered reports: ReportBooks(title, filter) prints every book that matches a Func<Book, bool>, so the caller decides the rule and Library stays generic.

## What I practiced

- Encapsulation with private setters and validation
- Separation of concerns across Book, Member and Library
- Delegation between objects
- Returning bool for operations that can fail

## How to run

```bash
cd LibrarySystem
dotnet run
```

## Usage

ReportBooks takes a title and a filter, and prints the books that match:

```csharp
library.ReportBooks("Robert Martin Books", b => b.Author == "Robert Martin");
library.ReportBooks("Available Books", b => b.IsAvailable);
```

## Output

```
1
True
False
```