namespace XRechnung.Validation;

public class BR_48 : BR
{
    public override string ID => "BR_48";

    public override string Description => "Jede Umsatzsteueraufschlüsselung \"VAT BREAKDOWN\" (BG-23) muss einen Umsatzsteuersatz gemäß einer Kategorie \"VAT category rate\" (BT-119) haben. Sofern die Rechnung von der Umsatzsteuer ausgenommen ist, ist „0“ zu übermitteln.";

    public override string Context => RuleContext.VATbreakdown;

    public override string Element => "BT-119";

    public override bool Validate(Invoice invoice)
    {
        return invoice.VATBreakdowns?.All(x => x.VATCategoryRate != null) is not false;
    }
}
