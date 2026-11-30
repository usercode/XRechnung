namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die Informationen über eine oder mehrere vorausgegangene Rechnung(en) enthalten.
/// </summary>
/// <remarks>
/// Das Informationselement ist zu verwenden, wenn eine vorangegangene Rechnung korrigiert wird, eine Abschlussrechnung auf vorangegangene Teilrechnungen Bezug nimmt oder eine Abschlussrechnung auf vorangegangene Vorauszahlungsrechnungen Bezug nimmt.
/// </remarks>
public class PrecedingInvoiceReference
{
    /// <summary>
    /// BT-25<br/>
    /// Die Kennung der vorausgegangenen Rechnung, auf die Bezug genommen wird.
    /// </summary>
    [Field("BT-25")]
    public required DocumentReference InvoiceReference { get; set; }

    /// <summary>
    /// BT-26<br/>
    /// Das Datum, zu dem die vorausgegangene Rechnung ausgestellt wurde.
    /// </summary>
    /// <remarks>
    /// Für den Fall, dass die Nummer der vorausgegangenen Rechnung (Preceding invoice identifier) nicht eindeutig ist, soll das Datum der vorausgegangenen Rechnung "Preceding Invoice issue date" (BT-26) angegeben werden.
    /// </remarks>
    [Field("BT-26")]
    public Date? InvoiceIssueDate { get; set; }
}
