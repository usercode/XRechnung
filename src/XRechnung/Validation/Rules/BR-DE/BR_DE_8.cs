namespace XRechnung.Validation;

public class BR_DE_8 : BR_S
{
    public override string ID => "BR-DE-8";

    public override string Description => "Das Element \"Buyer city\" (BT-52) muss übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.Buyer?.PostalAddress?.City?.Value.HasValue() is true;
    }
}
