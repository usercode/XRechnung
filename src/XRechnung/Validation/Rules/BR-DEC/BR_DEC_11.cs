namespace XRechnung.Validation;

public class BR_DEC_11 : BR_S
{
    public override string ID => "BR-DEC-11";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für die Summe der Zuschläge auf Dokumentebene (BT-108) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentTotals?.SumOfChargesOnDocumentLevel?.IsValid() is not false;
    }
}
