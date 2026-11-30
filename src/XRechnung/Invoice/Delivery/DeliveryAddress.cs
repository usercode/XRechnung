namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die Informationen über die Anschrift enthalten, an die die Waren geliefert oder an der die Dienstleistungen erbracht werden.Die Gruppe ist nur zu verwenden, wenn die Lieferanschrift von der Erwerberanschrift abweicht.Wenn die Waren abgeholt werden, ist die Abholadresse die Lieferadresse.Eine vollständige gültige Anschrift ist anzugeben.
/// </summary>
public class DeliveryAddress
{
    /// <summary>
    /// BT-75<br/>
    /// Die Hauptzeile einer Anschrift. Üblicherweise ist dies entweder Strasse und Hausnummer oder der Text „Postfach“ gefolgt von der Postfachnummer.
    /// </summary>
    [Field("BT-75")]
    public Text? AddressLine1{ get; set; }

    /// <summary>
    /// BT-76<br/>
    /// Eine zusätzliche Adresszeile in einer Anschrift, die verwendet werden kann, um weitere Einzelheiten in Ergänzung zur Hauptzeile anzugeben.
    /// </summary>
    [Field("BT-76")]
    public Text? AddressLine2 { get; set; }

    /// <summary>
    /// BT-165<br/>
    /// Eine zusätzliche Adresszeile in einer Anschrift, die verwendet werden kann, um weitere Einzelheiten in Ergänzung zur Hauptzeile anzugeben.
    /// </summary>
    [Field("BT-165")]
    public Text? AddressLine3 { get; set; }

    /// <summary>
    /// BT-77<br/>
    /// Die Bezeichnung der Stadt oder Gemeinde, in der sich die Erwerberanschrift befindet.
    /// </summary>
    [Field("BT-77")]
    public required Text City { get; set; }

    /// <summary>
    /// BT-78<br/>
    /// Die Postleitzahl.
    /// </summary>
    [Field("BT-78")]
    public required Text PostCode { get; set; }

    /// <summary>
    /// BT-80<br/>
    /// Ein Code, mit dem das Land bezeichnet wird.
    /// </summary>
    /// <remarks>
    /// Die Liste der zulässigen Länder ist bei der ISO 3166-1 „Codes for the representation of names of countries and their subdivisions“ erhältlich.Nur die Alpha - 2 - Darstellung darf verwendet werden.
    /// </remarks>
    [Field("BT-80")]
    public required CountryCode CountryCode { get; set; }

}
