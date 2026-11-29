namespace XRechnung.Validation;

public class BR_DE_7 : BR_S
{
    public override string ID => "BR-DE-7";

    public override string Description => "Das Element \"Seller contact email address\" (BT-43) muss übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.Seller?.Contact?.EmailAddress?.Value.HasValue() is true;
    }
}
