using System.Text.RegularExpressions;

namespace XRechnung.Validation;

public partial class Validator
{
    [GeneratedRegex(@"^([a-zA-Z])([a-zA-Z0-9+.-])+:.*")]
    private static partial Regex URL { get; }

    public static bool IsURL(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }       

        return URL.IsMatch(value);
    }
}
