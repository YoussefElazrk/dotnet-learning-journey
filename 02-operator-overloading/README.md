# 02 — Operator overloading

Teaching C# what an operator means for a type we wrote ourselves.

## Project: Billing

A tiny invoicing console app. Its only job is the `Money` type.

| Requirement | Where it lives |
| --- | --- |
| An amount together with its currency | `Money.cs` |
| Reject a negative amount | `Money.Amount` setter |
| Reject an empty currency | `Money.Currency` setter |
| Add two amounts of the same currency with `+` | `Money.operator +` |
| Reject mixing currencies | `Money.operator +` |
| Print as `150.00 EGP` | `Money.ToString` |

## Run it

```
dotnet run --project 02-operator-overloading/billing
```

Expected output:

```
100.50 USD
300.70 EGP
200.00 USD
300.50 USD
Error: Cannot add amounts with different currencies
```

## What I took away from it

- Operators are just static methods with a fixed name (`operator +`). They cannot be `override`, because they are not inherited.
- Validation only works if the constructor assigns through the properties. Assigning the private fields directly skips the setters, and every check becomes dead code.
- `ToString` is the single place that decides how a type is printed.
- Overloading `==` means also overloading `!=`, and overloading `<` means also overloading `>`, `<=`, `>=`. The compiler treats them as a set.
