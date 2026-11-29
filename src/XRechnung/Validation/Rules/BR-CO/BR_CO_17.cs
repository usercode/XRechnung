namespace XRechnung.Validation;

public class BR_CO_17 : BR_CO
{
    public override string ID => "BR-CO-17";

    public override string Description => "Der Inhalt des Elementes \"VAT category tax amount\" (BT-117) muss dem Inhalt des Elementes \"VAT category taxable amount\" (BT-116), multipliziert mit dem Inhalt des Elementes \"VAT category rate\" (BT-119) geteilt durch 100, gerundet auf zwei Dezimalstellen, entsprechen.";

    public override string Context => RuleContext.VATbreakdown;

    public override string Element => "BT-117";

    public override bool Validate(Invoice invoice)
    {
        return invoice.VATBreakdowns?.All(x => x.TaxAmount == x.TaxableAmount.GetPercentagePart(x.VATCategoryRate.Value)) is not false;
    }
}
