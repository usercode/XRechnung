namespace XRechnung.Validation;

public class BR_DEC_5 : BR_S
{
    public override string ID => "BR-DEC-5";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den Zuschlagsbetrag auf Dokumentebene (BT-99) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentLevelCharges?.All(x => x.Amount?.IsValid() is not false) is not false;
    }
}
