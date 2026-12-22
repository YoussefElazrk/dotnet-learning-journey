# .NET learning journey

This repository is my study log while I work through the C# / .NET backend roadmap
by hand. Every folder is one topic: the concept I was learning and the small
project I built to apply it.

The point is not finished products. It is a record I can reopen months later and
understand how a topic worked, and why the code looks the way it does.

## Topics

| # | Topic | Project | Notes |
| --- | --- | --- | --- |
| 01 | Classes, encapsulation, indexers, delegates, events | [library-system](01-classes-and-objects/library-system) | Library management console app. Grew across several topics. |
| 02 | Operator overloading | [billing](02-operator-overloading/billing) | `Money` type with `+`, validation and `ToString`. |
| 03 | Finalizers, Dispose and `using` | [invoice-log](03-finalizers/invoice-log) | A file logger that cleans up after itself. |

## How it is organised

```
01-classes-and-objects/
  library-system/        # its own solution, kept with its full git history
02-operator-overloading/
  billing/               # console project
  README.md              # what the topic was, requirements, what I learned
03-finalizers/
  invoice-log/           # console project
  README.md
```

Each topic folder has its own README with the requirements I was given, where
each requirement is implemented, and the takeaways. Each project runs on its own.

## Running a project

```
dotnet run --project 02-operator-overloading/billing
```

## Following along

The playlist I am working through is Metigator's C# course, in order, applied by
hand into a project per topic.
