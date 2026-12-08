namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die Informationen über den Steuervertreter des Verkäufers enthalten.
/// </summary>
public class SellerTaxRepresentativeParty
{
    /// <summary>
    /// BT-62<br />
    /// Der vollständige Name des Steuervertreters des Verkäufers
    /// </summary>
    [Field("BT-62")]
    public required Text Name { get; set; }

    /// <summary>
    /// BT-63<br />
    /// Die Umsatzsteuer-Identifikationsnummer des Steuervertreters des Verkäufers.
    /// </summary>
    /// <remarks>
    /// Die Umsatzsteuer-Identifikationsnummer mit vorangestelltem Präfix gem. EN ISO 3166-1 "Codes for the representation of names of countries and their subdivisions"
    /// </remarks>
    [Field("BT-63")]
    public required Identifier VATIdentifier { get; set; }

    /// <summary>
    /// BG-12<br />
    /// Eine Gruppe von Informationselementen, die Informationen über die Postanschrift des Steuervertreters enthalten.
    /// </summary>
    [Field("BG-12")]
    public required SellerTaxRepresentativePostalAddress PostalAddress { get; set; }
}
