namespace XRechnung.Validation;

public abstract class BR_CO : Rule
{
    public abstract string Context { get; }

    public abstract string Element { get; }
}
