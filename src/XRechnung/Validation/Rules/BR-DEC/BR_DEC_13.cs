namespace XRechnung.Validation;

public class BR_DEC_13 : BR_S
{
    public override string ID => "BR-DEC-13";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den Gesamt-USt.-Betrag der Rechnung (BT-110) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentTotals?.InvoiceTotalVATAmount?.IsValid() is not false;
    }
}
