namespace XRechnung.Validation;

public class BR_DEC_2 : BR_S
{
    public override string ID => "BR-DEC-2";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den Nachlassbasisbetrag auf Dokumentebene (BT-93) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentLevelAllowances?.All(x => x.BaseAmount?.IsValid() is not false) is not false;
    }
}
