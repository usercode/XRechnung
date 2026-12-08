namespace XRechnung.Validation;

public class BR_DE_24 : BR_S
{
    public override string ID => "BR-DE-24";

    public override string Description => "Wenn \"Payment means type code\" (BT-81) einen Schlüssel für Kartenzahlungen enthält (48, 54, 55), muss genau \"PAYMENT CARD INFORMATION\" (BG-18) übermittelt werden. \"CREDIT TRANSFER\" (BG-17) und \"DIRECT DEBIT\" (BG-19) dürfen in diesem Fall nicht übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        if (invoice.PaymentInstructions.PaymentMeansTypeCode == PaymentMeansCode.CreditCard || 
            invoice.PaymentInstructions.PaymentMeansTypeCode == PaymentMeansCode.DebitCard)
        {
            return invoice.PaymentInstructions.CreditTransfer?.Length == 0
                && invoice.PaymentInstructions.PaymentCardInformation is not null
                && invoice.PaymentInstructions.DirectDebit is null;
        }

        return true;
    }
}
