namespace XRechnung.Validation;

public class BR_45 : BR
{
    public override string ID => "BR_45";

    public override string Description => "Jede Umsatzsteueraufschlüsselung \"VAT BREAKDOWN\" (BG-23) muss die Summe aller nach dem jeweiligen Schlüssel zu versteuernden Beträge \"VAT category taxable amount\" (BT-116) aufweisen.";

    public override string Context => RuleContext.VATbreakdown;

    public override string Element => "BT-116";

    public override bool Validate(Invoice invoice)
    {
        return invoice.VATBreakdowns?.All(x => x.TaxableAmount != null) is not false;
    }
}
