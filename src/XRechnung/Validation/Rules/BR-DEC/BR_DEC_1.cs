namespace XRechnung.Validation;

public class BR_DEC_1 : BR_S
{
    public override string ID => "BR-DEC-1";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den Nachlassbetrag auf Dokumentebene (BT-92) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentLevelAllowances?.All(x => x.Amount?.IsValid() is not false) is not false;
    }
}
