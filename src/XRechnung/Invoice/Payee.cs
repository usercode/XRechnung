namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die Informationen über den Zahlungsempfänger enthalten. Die Gruppe wird genutzt, wenn der Zahlungsempfänger nicht mit dem Verkäufer identisch ist.
/// </summary>
public class Payee
{
    /// <summary>
    /// BT-59<br />
    /// Der Name des Zahlungsempfängers.
    /// </summary>
    /// <remarks>
    /// Wird verwendet, wenn der Zahlungsempfänger nicht mit dem Verkäufer identisch ist. Gleichwohl kann der Name des Zahlungsempfänger identisch sein mit dem Namen des Verkäufers.
    /// </remarks>
    [Field("BT-59")]
    public required Text Name { get; set; }
    
    /// <summary>
    /// BT-60<br />
    /// Eine Kennung für den Zahlungsempfänger.
    /// </summary>
    [Field("BT-60")]
    public Identifier? Identifier { get; set; }
    
    /// <summary>
    /// BT-61<br />
    /// Eine von einer offiziellen Registrierstelle ausgegebene Kennung, die den Zahlungsempfänger als einen Rechtsträger oder eine juristische Person identifiziert.
    /// </summary>
    [Field("BT-61")]
    public  Identifier? LegalRegistrationIdentifier { get; set; }
}
