namespace XRechnung.Validation;

public class BR_CO_25 : BR_CO
{
    public override string ID => "BR-CO-25";

    public override string Description => "Im Falle eines positiven Zahlbetrags \"Amount due for payment\" (BT-115) muss entweder das Element Fälligkeitsdatum \"Payment due date\" (BT-9) oder das Element Zahlungsbedingungen \"Payment terms\" (BT-20) vorhanden sein.";

    public override string Context => RuleContext.Invoice;

    public override string Element => "BT-9 / BT-20";

    public override bool Validate(Invoice invoice)
    {
        if (invoice.DocumentTotals?.AmountDueForPayment?.Value > 0)
        {
            return invoice.PaymentDueDate != null || invoice.PaymentTerms?.Value.HasValue() is true;
        }

        return true;
    }
}
