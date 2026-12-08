using System.Text.RegularExpressions;

namespace XRechnung.Validation;

public partial class Validator
{
    [GeneratedRegex(@"^[^@\s]+@([^@.\s]+\.)+[^@.\s]+$")]
    private static partial Regex Email { get; }

    public static bool IsEamil(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }       

        return Email.IsMatch(value);
    }
}
