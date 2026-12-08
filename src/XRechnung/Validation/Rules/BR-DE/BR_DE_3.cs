namespace XRechnung.Validation;

public class BR_DE_3 : BR_S
{
    public override string ID => "BR-DE-3";

    public override string Description => "Das Element \"Seller city\" (BT-37) muss übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.Seller?.PostalAddress?.City?.Value.HasValue() is true;
    }
}
