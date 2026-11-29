namespace XRechnung.Validation;

public class BR_DE_4 : BR_S
{
    public override string ID => "BR-DE-4";

    public override string Description => "Das Element \"Seller post code\" (BT-38) muss übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.Seller?.PostalAddress?.PostCode?.Value.HasValue() is true;
    }
}
