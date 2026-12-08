namespace XRechnung.Validation;

public class BR_DE_23 : BR_S
{
    public override string ID => "BR-DE-23";

    public override string Description => "Wenn \"Payment means type code\" (BT-81) einen Schlüssel für Überweisungen enthält (30, 58), muss\r\n\"CREDIT TRANSFER\" (BG-17) übermittelt werden. \"PAYMENT CARD INFORMATION\" (BG-18) und \"DIRECT DEBIT\" (BG-19) dürfen in diesem Fall nicht übermittelt werden.";

    public override bool Validate(Invoice invoice)
    {
        if (invoice.PaymentInstructions.PaymentMeansTypeCode == PaymentMeansCode.SEPA_CreditTransfer ||
            invoice.PaymentInstructions.PaymentMeansTypeCode == PaymentMeansCode.CreditTransfer)
        {
            return invoice.PaymentInstructions.CreditTransfer?.Length > 0 
                && invoice.PaymentInstructions.PaymentCardInformation is null
                && invoice.PaymentInstructions.DirectDebit is null;
        }

        return true;
    }
}
