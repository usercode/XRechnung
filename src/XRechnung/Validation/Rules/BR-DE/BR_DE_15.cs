namespace XRechnung.Validation;

public class BR_DE_15 : BR_S
{
    public override string ID => "BR-DE-15";

    public override string Description => "Das Element \"Buyer reference\" (BT-10) muss übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.BuyerReference?.Value.HasValue() is true;
    }
}
