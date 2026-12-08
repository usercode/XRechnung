namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die Informationen über die für die Zahlung genutzte Karte enthalten.
/// </summary>
public class PaymentCardInformation
{
    /// <summary>
    /// BT-87<br />
    /// Die Nummer der Kreditkarte, die für die Zahlung genutzt wurde.
    /// </summary>
    /// <remarks>
    /// In Übereinstimmung mit den für Kreditkarten geltenden Sicherheitsstandards darf eine Rechnung nicht die vollständige Kartennummer enthalten.
    /// </remarks>
    [Field("BT-87")]
    public required Text PrimaryAccountNumber { get; set; }
    
    /// <summary>
    /// BT-88<br />
    /// Name des Karteninhabers.
    /// </summary>
    [Field("BT-88")]
    public Text? HolderName { get; set; }
}
