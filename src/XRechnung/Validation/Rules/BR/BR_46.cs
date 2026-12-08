namespace XRechnung.Validation;

public class BR_46 : BR
{
    public override string ID => "BR_46";

    public override string Description => "Jede Umsatzsteueraufschlüsselung \"VAT BREAKDOWN\" (BG-23) muss den für die betreffende Umsatzsteuerkategorie zu entrichtenden Gesamtbetrag \"VAT category tax amount\" (BT-117) aufweisen.";

    public override string Context => RuleContext.VATbreakdown;

    public override string Element => "BT-117";

    public override bool Validate(Invoice invoice)
    {
        return invoice.VATBreakdowns?.All(x => x.TaxAmount != null) is not false;
    }
}
