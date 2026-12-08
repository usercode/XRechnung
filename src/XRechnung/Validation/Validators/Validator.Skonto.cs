using System.Text.RegularExpressions;

namespace XRechnung.Validation;

public partial class Validator
{
    [GeneratedRegex(@"(^|\r?\n)#(SKONTO)#TAGE=([0-9]+#PROZENT=[0-9]+\.[0-9]{2})(#BASISBETRAG=-?[0-9]+\.[0-9]{2})?#$")]
    private static partial Regex Skonto { get; }

    public static bool IsSkonto(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return Skonto.IsMatch(value);
    }
}
