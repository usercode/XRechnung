namespace XRechnung.Validation;

public class BR_DEC_23 : BR_S
{
    public override string ID => "BR-DEC-23";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den Gesamtbetrag einer Position (BT-131) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.InvoiceLines?.All(x=> x.NetAmount?.IsValid() is not false) is not false;
    }
}
