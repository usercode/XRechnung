namespace XRechnung.Validation;

public class BR_DEC_12 : BR_S
{
    public override string ID => "BR-DEC-12";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den Gesamtbetrag der Rechnung ohne USt. (BT-109) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentTotals?.InvoiceTotalAmountWithoutVAT?.IsValid() is not false;
    }
}
