namespace XRechnung.Validation;

public class BR_49 : BR
{
    public override string ID => "BR_49";

    public override string Description => "Die Zahlungsinstruktionen \"PAYMENT INSTRUCTIONS\" (BG-16) müssen den Zahlungsart-Code \"Payment means type code\" (BT-81) enthalten.";

    public override string Context => RuleContext.VATbreakdown;

    public override string Element => "BT-119";

    public override bool Validate(Invoice invoice)
    {
        return invoice.PaymentInstructions?.PaymentMeansTypeCode != null;
    }
}
