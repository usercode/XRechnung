namespace XRechnung;

public static class Amount2Extensions
{
    public static Amount? Sum(this IEnumerable<Amount> amounts)
    {
        if (amounts.Any() == false)
        {
            return null;
        }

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
