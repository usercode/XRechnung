namespace XRechnung.Validation;

public class BR_DE_9 : BR_S
{
    public override string ID => "BR-DE-9";

    public override string Description => "Das Element \"Buyer post code\" (BT-53) muss übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.Buyer?.PostalAddress?.PostCode?.Value.HasValue() is true;
    }
}
