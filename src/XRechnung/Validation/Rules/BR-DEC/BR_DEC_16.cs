namespace XRechnung.Validation;

public class BR_DEC_16 : BR_S
{
    public override string ID => "BR-DEC-16";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den bereits gezahlten Betrag (BT-113) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentTotals?.PaidAmount?.IsValid() is not false;
    }
}
