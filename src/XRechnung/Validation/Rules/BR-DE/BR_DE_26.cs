namespace XRechnung.Validation;

public class BR_DE_26 : BR_S
{
    public override string ID => "BR-DE-26";

    public override string Description => "Wenn im Element \"Invoice type code\" (BT-3) der Code 384 (Corrected invoice) übergeben wird, soll \"PRECEDING INVOICE REFERENCE\" (BG-3) mind. einmal vorhanden sein.";

    public override bool Validate(Invoice invoice)
    {
        if (invoice.InvoiceTypeCode == InvoiceTypeCode.CorrectedInvoice)
        {
            return invoice.PrecedingInvoiceReference?.Length > 0;
        }

        return true;
    }
}
