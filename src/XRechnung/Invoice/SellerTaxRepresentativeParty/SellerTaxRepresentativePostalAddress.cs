namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die Informationen über die Postanschrift des Steuervertreters enthalten.
/// </summary>
public class SellerTaxRepresentativePostalAddress
{
    /// <summary>
    /// Die Hauptzeile in einer Anschrift. Üblicherweise ist dies entweder Strasse und Hausnummer oder der Text „Postfach“ gefolgt von der Postfachnummer.
    /// </summary>
    [Field("BT-64")]
    public Text? AddressLine1 { get; set; }

    /// <summary>
    /// Eine zusätzliche Adresszeile in einer Anschrift, die verwendet werden kann, um weitere Einzelheiten in Ergänzung zur Hauptzeile anzugeben.
    /// </summary>
    [Field("BT-65")]
    public Text? AddressLine2 { get; set; }

    /// <summary>
    /// Eine zusätzliche Adresszeile in einer Anschrift, die verwendet werden kann, um weitere Einzelheiten in Ergänzung zur Hauptzeile anzugeben.
    /// </summary>
    [Field("BT-164")]
    public Text? AddressLine3 { get; set; }

    /// <summary>
    /// Die Bezeichnung der Stadt oder Gemeinde, in der sich die Anschrift des Steuervertreters befindet.
    /// </summary>
    [Field("BT-66")]
    public Text? City { get; set; }

    /// <summary>
    /// Die Postleitzahl.
    /// </summary>
    [Field("BT-67")]
    public Text? PostalCode { get; set; }

    /// <summary>
    /// Ein Code, mit dem das Land bezeichnet wird.
    /// </summary>
    /// <remarks>
    /// Die Liste der zulässigen Länder ist bei der ISO 3166-1 „Codes for the representation of names of countries and their subdivisions“ erhältlich.Nur die Alpha - 2 - Darstellung darf verwendet werden.
    /// </remarks>
    [Field("BT-69")]
    public required CountryCode CountryCode { get; set; }
}
