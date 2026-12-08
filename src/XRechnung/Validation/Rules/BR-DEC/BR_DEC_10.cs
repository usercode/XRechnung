namespace XRechnung.Validation;

public class BR_DEC_10 : BR_S
{
    public override string ID => "BR-DEC-10";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für die Summe der Nachlässe auf Dokumentebene (BT-107) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentTotals?.SumOfAllowancesOnDocumentLevel?.IsValid() is not false;
    }
}
