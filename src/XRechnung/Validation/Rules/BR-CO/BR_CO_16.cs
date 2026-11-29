namespace XRechnung.Validation;

public class BR_CO_16 : BR_CO
{
    public override string ID => "BR-CO-16";

    public override string Description => "Der Inhalt des Elementes \"Amount due for payment\" (BT-115) muss dem Inhalt des Elementes \"Invoice total amount with\r\nVAT\" (BT-112) abzüglich dem Inhalt des Elementes \"Paid amount\" (BT-113) zuzüglich dem Inhalt des Elementes \"Rounding amount\" (BT-114) entsprechen.";

    public override string Context => RuleContext.DocumentTotals;

    public override string Element => "BT-115";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentTotals.AmountDueForPayment == invoice.DocumentTotals.InvoiceTotalAmountWithVAT - invoice.DocumentTotals.PaidAmount;
    }
}
