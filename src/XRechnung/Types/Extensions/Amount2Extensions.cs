using System.Diagnostics.CodeAnalysis;

namespace XRechnung;

public static class Amount2Extensions
{
    [return: NotNullIfNotNull(nameof(currencyCode))]
    public static Amount? Sum(this IEnumerable<Amount> amounts, CurrencyCode? currencyCode = null)
    {        
        var enumerator = amounts.GetEnumerator();

        if (enumerator.MoveNext() == false)
        {
            if (currencyCode != null)
            {
                return new Amount() { Value = 0, CurrencyCode = currencyCode };
            }
            
            return null;
        }

        Amount first = enumerator.Current;

        while (enumerator.MoveNext())
        {
            first += enumerator.Current;
        }

        return first;
    }
}
