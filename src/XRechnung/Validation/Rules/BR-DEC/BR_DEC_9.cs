namespace XRechnung.Validation;

public class BR_DEC_9 : BR_S
{
    public override string ID => "BR-DEC-9";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für die Summe der Nettobeträge der Rechnungspositionen (BT-106) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentTotals?.SumOfInvoiceLineNetAmount?.IsValid() is not false;
    }
}
