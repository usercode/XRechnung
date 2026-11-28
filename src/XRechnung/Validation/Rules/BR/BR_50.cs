namespace XRechnung.Validation;

public class BR_50 : BR
{
    public override string ID => "BR_50";

    public override string Description => "Die Kennung des Kontos, auf das die Zahlung erfolgen soll \"Payment account identifier\" (BT-84), muss angegeben werden, wenn Überweisungsinformationen \"CREDIT TRANSFER\" (BG-17)in der Rechnung angegeben werden.";

    public override string Context => RuleContext.AccountInformation;

    public override string Element => "BT-84";

    public override bool Validate(Invoice invoice)
    {
        return invoice.PaymentInstructions?.CreditTransfer?.All(x => x.AccountIdentifier?.Value.HasValue() is true) is not false;
    }
}
