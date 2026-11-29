using System.Text.RegularExpressions;

namespace XRechnung.Validation;

public partial class Validator
{

    [GeneratedRegex(@"[\s]")]
    private static partial Regex Whitespaces { get; }

    private static string RemoveWhitespaces(string value)
    {
       return Whitespaces.Replace(value, "");
    }
}
