namespace XRechnung.Validation;

public class BR_CO_3 : BR_CO
{
    public override string ID => "BR-CO-3";

    public override string Description => "Umsatzsteuerdatum \"Value added tax point date\" (BT-7) und Code für das Umsatzsteuerdatum \"Value added tax point date code\" (BT-8) schließen sich gegenseitig aus.";

    public override string Context => RuleContext.Invoice;

    public override string Element => "BT-7 / BT-8";

    public override bool Validate(Invoice invoice)
    {
        return invoice.VATPointDate == null || invoice.VATPointDateCode == null;
    }
}
