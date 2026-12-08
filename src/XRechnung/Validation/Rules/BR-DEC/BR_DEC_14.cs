namespace XRechnung.Validation;

public class BR_DEC_14 : BR_S
{
    public override string ID => "BR-DEC-14";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den Gesamtbetrag der Rechnung mit USt. (BT-112) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentTotals?.InvoiceTotalAmountWithVAT?.IsValid() is not false;
    }
}
