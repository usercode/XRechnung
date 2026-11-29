namespace XRechnung.Validation;

public class BR_DE_17 : BR_S
{
    public override string ID => "BR-DE-17";

    public override string Description => "Mit dem Element \"Invoice type code\" (BT-3) sollen folgende Codes aus der Codeliste UNTDID 1001 übermittelt werden:";

    public override bool Validate(Invoice invoice)
    {
        return InvoiceTypeCode.IsValid(invoice.InvoiceTypeCode?.Value);
    }
}
