namespace XRechnung.Validation;

public class BR_DEC_18 : BR_S
{
    public override string ID => "BR-DEC-18";

    public override string Description => "Die maximal zulässige Anzahl von Dezimalstellen für den fälligen Zahlungsbetrag (BT-115) ist 2.";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DocumentTotals?.AmountDueForPayment?.IsValid() is not false;
    }
}
