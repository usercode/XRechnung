namespace XRechnung.Validation;

public class BR_DE_25 : BR_S
{
    public override string ID => "BR-DE-25";

    public override string Description => "Wenn \"Payment means type code\" (BT-81) einen Schlüssel für Lastschriften enthält (59), muss genau \"DIRECT DEBIT\" (BG-19) übermittelt werden. \"CREDIT TRANSFER\" (BG-17) und \"PAYMENT CARD INFORMATION\" (BG-18) dürfen in diesem Fall nicht übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        if (invoice.PaymentInstructions.PaymentMeansTypeCode == PaymentMeansCode.CreditCard || 
            invoice.PaymentInstructions.PaymentMeansTypeCode == PaymentMeansCode.DebitCard)
        {
            return invoice.PaymentInstructions.CreditTransfer?.Length == 0
                && invoice.PaymentInstructions.PaymentCardInformation is null
                && invoice.PaymentInstructions.DirectDebit is not null;
        }

        return true;
    }
}
