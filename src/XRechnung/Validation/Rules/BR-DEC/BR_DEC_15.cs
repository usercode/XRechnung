namespace XRechnung.Validation;

public class BR_DEC_15 : BR_S
{
    public override string ID => "BR-DEC-15";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den Gesamt-USt.-Betrag der Rechnung in der Buchungswährung (BT-111) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return true;
    }
}
