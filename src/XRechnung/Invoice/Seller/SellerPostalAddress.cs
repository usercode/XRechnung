namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die Informationen über die Verkäuferanschrift enthalten.
/// </summary>
public class SellerPostalAddress : IPostalAddress
{
    /// <summary>
    /// BT-35<br/>
    /// Die Hauptzeile einer Anschrift. Üblicherweise ist dies entweder Strasse und Hausnummer oder der Text „Postfach“ gefolgt von der Postfachnummer.
    /// </summary>
    [Field("BT-35")]
    public Text? AddressLine1{ get; set; }

    /// <summary>
    /// BT-36<br/>
    /// Eine zusätzliche Adresszeile in einer Anschrift, die verwendet werden kann, um weitere Einzelheiten in Ergänzung zur Hauptzeile anzugeben.
    /// </summary>
    [Field("BT-36")]
    public Text? AddressLine2 { get; set; }

    /// <summary>
    /// BT-162<br/>
    /// Eine zusätzliche Adresszeile in einer Anschrift, die verwendet werden kann, um weitere Einzelheiten in Ergänzung zur Hauptzeile anzugeben.
    /// </summary>
    [Field("BT-162")]
    public Text? AddressLine3 { get; set; }

    /// <summary>
    /// BT-37<br/>
    /// Die Bezeichnung der Stadt oder Gemeinde, in der sich die Erwerberanschrift befindet.
    /// </summary>
    [Field("BT-37")]
    public required Text City { get; set; }

    /// <summary>
    /// BT-38<br/>
    /// Die Postleitzahl.
    /// </summary>
    [Field("BT-38")]
    public required Text PostCode { get; set; }

    /// <summary>
    /// BT-40<br/>
    /// Ein Code, mit dem das Land bezeichnet wird.
    /// </summary>
    /// <remarks>
    /// Die Liste der zulässigen Länder ist bei der ISO 3166-1 „Codes for the representation of names of countries and their subdivisions“ erhältlich.Nur die Alpha - 2 - Darstellung darf verwendet werden.
    /// </remarks>
    [Field("BT-40")]
    public required CountryCode CountryCode { get; set; }

}
