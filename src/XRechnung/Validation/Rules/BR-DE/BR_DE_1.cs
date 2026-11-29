namespace XRechnung.Validation;

public class BR_DE_1 : BR_S
{
    public override string ID => "BR-DE-1";

    public override string Description => "Eine Rechnung (INVOICE) muss Angaben zu \"PAYMENT INSTRUCTIONS\" (BG-16) enthalten.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.PaymentInstructions != null;
    }
}
