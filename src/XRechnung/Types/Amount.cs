using System.Diagnostics.CodeAnalysis;

namespace XRechnung;

/// <summary>
/// Mit diesem Datentyp wird der dem Preis eines Einzelpostens entsprechende Betrag abgebildet. Dieser Geldwert kann mit der jeweiligen Mengenangabe zum Einzelposten multipliziert werden. Der Datentyp basiert auf dem Typ „Unit Price Amount“, wie in ISO 15000-5:2014 Anhang B definiert.
/// </summary>
public record class Amount
{
    /// <summary>
    /// Der Betrag wird mit zwei Nachkommastellen angegeben.
    /// </summary>
    public required decimal Value { get; init; }

    public required CurrencyCode CurrencyCode { get; init; }

    public override string ToString()
    {
        return FormattableString.Invariant($"{Value} {CurrencyCode.Value}");
    }

    /// <summary>
    /// Der Betrag darf maximal nur zwei Nachkommastellen besitzen.
    /// </summary>
    public bool IsValid()
    {
        return Value.Scale <= 2;
    }

    public Amount GetPercentagePart(decimal percentage)
    {
        return new Amount() 
        { 
            Value = Math.Round(Value * percentage / 100, 2, MidpointRounding.AwayFromZero), 
            CurrencyCode = CurrencyCode 
        };
    }

    public static Amount operator +(Amount amount, Percentage percentage)
    {
        return amount + amount.GetPercentagePart(percentage.Value);
    }
    
    public static Amount operator -(Amount amount, Percentage percentage)
    {
        return amount - amount.GetPercentagePart(percentage.Value);
    }

    [return: NotNullIfNotNull(nameof(left))]
    [return: NotNullIfNotNull(nameof(right))]
    public static Amount? operator +(Amount? left, Amount? right)
    {
        return ArithmeticOperation(left, right, (a, b) => a + b);
    }

    [return: NotNullIfNotNull(nameof(left))]
    [return: NotNullIfNotNull(nameof(right))]
    public static Amount? operator -(Amount? left, Amount? right)
    {
        return ArithmeticOperation(left, right, (a, b) => a - b);
    }
    
    [return: NotNullIfNotNull(nameof(left))]
    [return: NotNullIfNotNull(nameof(right))]
    private static Amount? ArithmeticOperation(Amount? left, Amount? right, Func<decimal, decimal, decimal> operation)
    {
        if (left is null)
        {
            if (right is null)
            {
                return null;
            }
            else
            {
                return right;
            }
        }
        else if (right is null)
        {
            return left;
        }

        if (left.CurrencyCode != right.CurrencyCode)
        {
            throw new Exception();
        }

        return new Amount() { Value = operation(left.Value, right.Value), CurrencyCode = left.CurrencyCode };
    }
}
