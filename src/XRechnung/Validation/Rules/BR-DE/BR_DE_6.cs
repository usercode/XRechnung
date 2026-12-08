namespace XRechnung.Validation;

public class BR_DE_6 : BR_S
{
    public override string ID => "BR-DE-6";

    public override string Description => "Das Element \"Seller contact telephone number\" (BT-42) muss übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.Seller?.Contact?.TelephoneNumber?.Value.HasValue() is true;
    }
}
