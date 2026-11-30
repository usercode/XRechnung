namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die Kontaktinformationen des Verkäufers enthalten.
/// </summary>
public class SellerContact
{
    /// <summary>
    /// BT-41<br/>
    /// Angaben zu Ansprechpartner oder Kontaktstelle (wie z. B. Name einer Person, Abteilungs- oder Bürobezeichnung).
    /// </summary>
    [Field("BT-41")]
    public required Text Name { get; set; }

    /// <summary>
    /// BT-42<br/>
    /// Telefonnummer des Ansprechpartners oder der Kontaktstelle
    /// </summary>
    [Field("BT-42")]
    public required Text TelephoneNumber { get; set; }

    /// <summary>
    /// BT-43<br/>
    /// Eine E-Mail-Adresse des Ansprechpartners oder der Kontaktstelle.
    /// </summary>
    [Field("BT-43")]
    public required Text EmailAddress { get; set; }
}
