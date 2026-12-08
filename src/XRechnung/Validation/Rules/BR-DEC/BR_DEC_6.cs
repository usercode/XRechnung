namespace XRechnung.Validation;

public class BR_DEC_6 : BR_S
{
    public override string ID => "BR-DEC-6";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den Zuschlagsbasisbetrag auf Dokumentebene (BT-100) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentLevelCharges?.All(x => x.BaseAmount?.IsValid() is not false) is not false;
    }
}
