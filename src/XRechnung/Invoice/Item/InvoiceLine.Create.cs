namespace XRechnung;

public partial class InvoiceLine
{
    public static InvoiceLine Create(Identifier identifier, Text name, Quantity quantity, UnitPriceAmount itemNetPrice, Percentage standardTaxRate)
    {        
        return new InvoiceLine()
        {
            Identifier = identifier,
            Quantity = quantity,
            NetAmount = itemNetPrice * quantity,
            PriceDetails = new PriceDetails() { ItemNetPrice = itemNetPrice },
            VATInformations = new VATInformation() { VATCategoryCode = VATCategoryCode.StandardRate, VATRate = standardTaxRate },
            Item = new ItemInformation() { Name = name }
        };
    }
}