namespace XRechnung.Validation;

public class BR_DE_2 : BR_S
{
    public override string ID => "BR-DE-2";

    public override string Description => "Die Gruppe \"SELLER CONTACT\" (BG-6) muss übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.Seller?.Contact != null;
    }
}
