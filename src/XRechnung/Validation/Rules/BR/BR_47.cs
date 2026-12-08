namespace XRechnung.Validation;

public class BR_47 : BR
{
    public override string ID => "BR_47";

    public override string Description => "Jede Umsatzsteueraufschlüsselung \"VAT BREAKDOWN\" (BG-23) muss über eine codierte Bezeichnung einer Umsatzsteuerkategorie \"VAT category code\" (BT-118) definiert werden.";

    public override string Context => RuleContext.VATbreakdown;

    public override string Element => "BT-118";

    public override bool Validate(Invoice invoice)
    {
        return invoice.VATBreakdowns?.All(x => x.VATCategoryCode?.Value.HasValue() is true) is not false;
    }
}
