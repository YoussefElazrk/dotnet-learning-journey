namespace Billing;

/// <summary>
/// Represents a money amount with a currency.
///
/// Why a type instead of a plain decimal: an amount on its own does not say
/// what it is worth. Pairing the value with its currency means the compiler
/// helps us avoid adding EGP to USD by accident.
///
/// The two properties validate their input in the setter, so an invalid Money
/// object cannot exist: a negative amount or a blank currency is rejected the
/// moment it is created.
/// </summary>
public class Money
{
    private decimal _amount;
    private string _currency;

    public decimal Amount
    {
        get
        {
            return _amount;
        }
        private set
        {
            // Money cannot be negative. If we ever need negative values
            // (refunds, for example), that belongs to a separate type.
            if (value < 0)
                throw new ArgumentException("Amount cannot be negative");

            _amount = value;
        }
    }

    public string Currency
    {
        get { return _currency; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Currency cannot be null or empty");

            _currency = value;
        }
    }

    /// <summary>
    /// The constructor assigns through the properties, not through the fields.
    /// That is what makes the validation above actually run. Assigning _amount
    /// and _currency directly would skip every check.
    /// </summary>
    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    /// <summary>
    /// Operator overloading: we teach C# what "+" means for two Money values.
    ///
    /// The method must be static, because the operation belongs to the two
    /// operands together, not to a single instance. There is no "override"
    /// here: we are not replacing an inherited method, we are defining an
    /// operator that does not exist for this type yet.
    ///
    /// Adding two different currencies is meaningless, so it throws instead of
    /// quietly producing a wrong number.
    /// </summary>
    public static Money operator +(Money m1, Money m2)
    {
        if (m1.Currency != m2.Currency)
            throw new InvalidOperationException("Cannot add amounts with different currencies");

        return new Money(m1.Amount + m2.Amount, m1.Currency);
    }

    /// <summary>
    /// ToString is the method the .NET runtime calls whenever an object is
    /// printed, so overriding it gives every print of a Money the same format.
    /// "F2" prints the amount with exactly two decimal places, which is how
    /// money is normally displayed.
    /// </summary>
    public override string ToString()
    {
        return $"{Amount:F2} {Currency}";
    }
}
