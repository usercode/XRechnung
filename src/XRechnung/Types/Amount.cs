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
    public required decimal Value { get; set; }

    public required CurrencyCode CurrencyCode { get; set; }

    public override string ToString()
    {
        return FormattableString.Invariant($"{Value} {CurrencyCode.Value}");
    }

    [return: NotNullIfNotNull(nameof(left))]
    [return: NotNullIfNotNull(nameof(right))]
    public static Amount? operator +(Amount? left, Amount? right)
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

        return new Amount() { Value = left.Value + right.Value, CurrencyCode = left.CurrencyCode };
    }

    [return: NotNullIfNotNull(nameof(left))]
    [return: NotNullIfNotNull(nameof(right))]
    public static Amount? operator -(Amount? left, Amount? right)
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

        return new Amount() { Value = left.Value - right.Value, CurrencyCode = left.CurrencyCode };
    }
}
