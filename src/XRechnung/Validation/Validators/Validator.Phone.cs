using System.Text.RegularExpressions;

namespace XRechnung.Validation;

public partial class Validator
{
    [GeneratedRegex(@".*([0-9].*){3,}.*")]
    private static partial Regex Phone { get; }

    public static bool IsPhone(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return Phone.IsMatch(value);
    }
}
