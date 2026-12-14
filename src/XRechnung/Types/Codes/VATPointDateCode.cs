namespace XRechnung;

/// <summary>
/// UNTDID 2005
/// </summary>
public record class VATPointDateCode : Code
{
    public static VATPointDateCode InvoiceDate => new() { Value = "3" };
    public static VATPointDateCode DeliveryDate => new() { Value = "35" };
    public static VATPointDateCode PaidToDate => new() { Value = "432" };
    
    
}