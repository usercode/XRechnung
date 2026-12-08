using System.Diagnostics.CodeAnalysis;

namespace XRechnung;

public static class Amount2Extensions
{
    public static Amount SumOrZero(this IEnumerable<Amount> amounts, CurrencyCode currencyCode)
    {
        Amount? result = amounts.Sum();
        
        return result ?? new Amount() { Value = 0, CurrencyCode = currencyCode };
    }
    
    public static Amount? Sum(this IEnumerable<Amount> amounts)
    {        
        var enumerator = amounts.GetEnumerator();

        if (enumerator.MoveNext() == false)
        {            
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
