namespace XRechnung.Validation;

public class BR_CO_18 : BR_CO
{
    public override string ID => "BR-CO-18";

    public override string Description => "Eine Rechnung (INVOICE) muss mindestens eine Gruppe zur Umsatzsteueraufschlüsselung \"VAT BREAKDOWN\" (BG-23) enthalten.";

    public override string Context => RuleContext.VATbreakdown;

    public override string Element => "BG-23";

    public override bool Validate(Invoice invoice)
    {
        return invoice.VATBreakdowns?.Length > 0;
    }
}
