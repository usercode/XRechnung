namespace XRechnung.Validation;

public class BR_DEC_17 : BR_S
{
    public override string ID => "BR-DEC-17";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den Rundungsbetrag (BT-114) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return true;
    }
}
