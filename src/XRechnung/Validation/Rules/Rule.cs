using XRechnung.Validation;

namespace XRechnung;

public abstract class Rule
{
    public virtual RuleLevel Level { get; } = RuleLevel.Fatal;

    public abstract string ID { get; }

    public abstract string Description { get; }

    public abstract bool Validate(Invoice invoice);
}
