using System.Text.RegularExpressions;

namespace XRechnung.Validation;

public partial class Validator
{
    [GeneratedRegex(@"^[A-Z]{2}[0-9]{2}[a-zA-Z0-9]{0,30}$")]
    private static partial Regex IBAN { get; }

    public static bool IsIBAN(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        value = RemoveWhitespaces(value);

        return IBAN.IsMatch(value);
    }
}
