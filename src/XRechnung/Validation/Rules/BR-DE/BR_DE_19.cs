namespace XRechnung.Validation;

public class BR_DE_19 : BR_S
{
    public override string ID => "BR-DE-19";

    public override string Description => "\"Payment account identifier\" (BT-84) soll eine korrekte IBAN enthalten, wenn in \"Payment means type code\" (BT-81) mit dem Code 58 SEPA als Zahlungsmittel gefordert wird.";

    public override bool Validate(Invoice invoice)
    {
        if (invoice.PaymentInstructions?.PaymentMeansTypeCode == PaymentMeansCode.SEPA_CreditTransfer)
        {
            return invoice.PaymentInstructions?.CreditTransfer?.All(x => Validator.IsIBAN(x.AccountIdentifier.Value)) is not false;
        }

        return true;
    }
}
