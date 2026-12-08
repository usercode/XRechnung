namespace XRechnung;

public static partial class InvoiceExtensions
{
    public static Invoice With(this Invoice invoice, Action<Invoice> config)
    {
        config(invoice);

        return invoice;
    }
    
    public static InvoiceLine With(this InvoiceLine line, Action<InvoiceLine> config)
    {
        config(line);

        return line;
    }
}
