using System.Globalization;

namespace XRechnung.Extensions;

public static class DecimalExtensions
{
    public static string ToMinTwoDecimals(this decimal value)
    {
        decimal trimmed = value / 1.0000000000000000000000000000m;
        return trimmed.ToString("0.00############################", CultureInfo.InvariantCulture);
    }
}
