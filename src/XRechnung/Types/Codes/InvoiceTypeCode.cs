namespace XRechnung;

/// <summary>
/// Der Rechnungstyp muss gemäß UNTDID 1001, spezifiziert werden.
/// </summary>
public record class InvoiceTypeCode : Code
{
    public static InvoiceTypeCode PartialInvoice => new() { Value = "326" };
    public static InvoiceTypeCode CommercialInvoice => new() { Value = "380" };
    public static InvoiceTypeCode CorrectedInvoice => new() { Value = "384" };
    public static InvoiceTypeCode SelfBilledInvoice => new() { Value = "389" };
    public static InvoiceTypeCode CreditNote => new() { Value = "381" };
    public static InvoiceTypeCode PartialConstructionInvoice => new() { Value = "875" };
    public static InvoiceTypeCode PartialFinalConstructionInvoice => new() { Value = "876" };
    public static InvoiceTypeCode FinalConstructionInvoice => new() { Value = "877" };

    public static bool IsValid(string? value)
    {
        return value is "326" or "380" or "384" or "389" or "381" or "875" or "876" or "877";
    }
}
