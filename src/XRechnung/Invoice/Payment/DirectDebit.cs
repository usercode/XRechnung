namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die spezifische Informationen über die vorgesehene Lastschrift geben.
/// </summary>
public class DirectDebit
{
    /// <summary>
    /// BT-89<br/>
    /// Eindeutige Kennung, die vom Zahlungsempfänger zur Referenzierung der Einzugsermächtigung zugewiesen wird (Mandatsreferenznummer).
    /// </summary>
    [Field("BT-89")]
    public required Identifier MandateReferenceIdentifier { get; set; }

    /// <summary>
    /// BT-90<br/>
    /// Die eindeutige Kennung des Verkäufers (Seller) oder des Zahlungsempfängers (Payee), um am SEPA-Lastschriftverfahren teilnehmen zu können (Gläubiger-ID).
    /// </summary>
    [Field("BT-90")]
    public required Identifier BankAssignedCreditorIdentifier { get; set; }

    /// <summary>
    /// BT-91<br/>
    /// Die Kennung des Kontos, von dem die Lastschrift erfolgen soll: IBAN für Zahlungen im SEPA-Raum, Kontonummer oder IBAN im Falle von Auslandszahlungen.
    /// </summary>
    [Field("BT-91")]
    public required Identifier DebitedAccountIdentifier { get; set; }
}
