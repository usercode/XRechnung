namespace XRechnung;

/// <summary>
/// Duty or tax or fee category code
/// <br /><br />
/// Die Codeliste basiert auf der Codeliste 5305 (Duty or tax or fee category code) des United Trade Data Interchange Directory (UNTDID). Sie ist konform zur DIN EN16931-1:2017 und zu dem darauf basierenden Standard XRechnung. EN16931-3-2, 3-3, 3-4 Annex A definiert eine Untermenge dieser Liste. Des Weiteren enthält sie alle Einträge, die für die Nutzung im Kontext des Standards XBestellung benötigt werden.
/// <br /><br />
/// https://www.xrepository.de/details/urn:xoev-de:kosit:codeliste:untdid.5305_3
/// </summary>
public record class VATCategoryCode : Code
{
    /// <summary>
    /// Code specifying that the rate is based on mixed tax.
    /// </summary>
    public static VATCategoryCode MixedTaxRate => new() { Value = "A" };

    /// <summary>
    /// Tax rate is lower than standard rate.
    /// </summary>
    public static VATCategoryCode LowerRate => new() { Value = "AA" };

    /// <summary>
    /// A tax category code indicating the item is tax exempt when the item is bought for future resale.
    /// </summary>
    public static VATCategoryCode ExemptForResale => new() { Value = "AB" };

    /// <summary>
    /// A code to indicate that the Value Added Tax (VAT) amount which is due on the current invoice is to be paid on receipt of a separate VAT payment request.
    /// </summary>
    public static VATCategoryCode ValueAddedTaxVATNotNowDueForPayment => new() { Value = "AC" };

    /// <summary>
    /// A code to indicate that the Value Added Tax (VAT) amount of a previous invoice is to be paid.
    /// </summary>
    public static VATCategoryCode ValueAddedTaxVATDueFromAPreviousInvoice => new() { Value = "AD" };

    /// <summary>
    /// Code specifying that the standard VAT rate is levied from the invoicee.
    /// </summary>
    public static VATCategoryCode VATReverseCharge => new() { Value = "AE" };

    /// <summary>
    /// VAT not to be paid to the issuer of the invoice but directly to relevant tax authority.
    /// </summary>
    public static VATCategoryCode TransferredVAT => new() { Value = "B" };

    /// <summary>
    /// Duty associated with shipment of goods is paid by the supplier; customer receives goods with duty paid.
    /// </summary>
    public static VATCategoryCode DutyPaidBySupplier => new() { Value = "C" };

    /// <summary>
    /// Indication that the VAT margin scheme for travel agents is applied.
    /// </summary>
    public static VATCategoryCode ValueAddedTaxVATMarginSchemeTravelAgents => new() { Value = "D" };

    /// <summary>
    /// Code specifying that taxes are not applicable.
    /// </summary>
    public static VATCategoryCode ExemptFromTax => new() { Value = "E" };

    /// <summary>
    /// Indication that the VAT margin scheme for second-hand goods is applied.
    /// </summary>
    public static VATCategoryCode ValueAddedTaxVATMarginSchemeSecondHandGoods => new() { Value = "F" };

    /// <summary>
    /// Code specifying that the item is free export and taxes are not charged.
    /// </summary>
    public static VATCategoryCode FreeExportItem => new() { Value = "G" };

    /// <summary>
    /// Code specifying a higher rate of duty or tax or fee.
    /// </summary>
    public static VATCategoryCode HigherRate => new() { Value = "H" };

    /// <summary>
    /// Indication that the VAT margin scheme for works of art is applied.
    /// </summary>
    public static VATCategoryCode ValueAddedTaxVATMarginSchemeWorksOfArtMarginSchemeWorksOfArt => new() { Value = "I" };

    /// <summary>
    /// Indication that the VAT margin scheme for collector’s items and antiques is applied.
    /// </summary>
    public static VATCategoryCode ValueAddedTaxVATMarginSchemeCollectorSItemsAndAntiques => new() { Value = "J" };

    /// <summary>
    /// A tax category code indicating the item is VAT exempt due to an intra-community supply in the European Economic Area.
    /// </summary>
    public static VATCategoryCode VATExemptForEEAIntraCommunitySupplyOfGoodsAndServices => new() { Value = "K" };

    /// <summary>
    /// Impuesto General Indirecto Canario (IGIC) is an indirect tax levied on goods and services supplied in the Canary Islands (Spain) by traders and professionals, as well as on import of goods.
    /// </summary>
    public static VATCategoryCode CanaryIslandsGeneralIndirectTax => new() { Value = "L" };

    /// <summary>
    /// Impuesto sobre la Producción, los Servicios y la Importación (IPSI) is an indirect municipal tax, levied on the production, processing and import of all kinds of movable tangible property, the supply of services and the transfer of immovable property located in the cities of Ceuta and Melilla.
    /// </summary>
    public static VATCategoryCode TaxForProductionServicesAndImportationInCeutaAndMelilla => new() { Value = "M" };

    /// <summary>
    /// Code specifying that taxes are not applicable to the services.
    /// </summary>
    public static VATCategoryCode ServicesOutsideScopeOfTax => new() { Value = "O" };

    /// <summary>
    /// Code specifying the standard rate.
    /// </summary>
    public static VATCategoryCode StandardRate => new() { Value = "S" };

    /// <summary>
    /// Code specifying that the goods are at a zero rate.
    /// </summary>
    public static VATCategoryCode ZeroRatedGoods => new() { Value = "Z" };

}
