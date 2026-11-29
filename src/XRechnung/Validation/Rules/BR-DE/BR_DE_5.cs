namespace XRechnung.Validation;

public class BR_DE_5 : BR_S
{
    public override string ID => "BR-DE-5";

    public override string Description => "Das Element \"Seller contact point\" (BT-41) muss übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.Seller?.Contact?.Name?.Value.HasValue() is true;
    }
}
