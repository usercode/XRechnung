namespace XRechnung.Validation;

public abstract class BR : Rule
{
    public abstract string Context { get; }

    public abstract string Element { get; }
}
