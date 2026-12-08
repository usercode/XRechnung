namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die Informationen darüber enthalten, wie die Zahlung erfolgen soll.
/// </summary>
public class PaymentInstructions
{
    /// <summary>
    /// BT-81<br/>
    /// Das als Code ausgedrückte erwartete oder genutzte Zahlungsmittel. Hierzu wird auf die Codeliste UNTDID 4461 verwiesen.
    /// </summary>
    [Field("BT-81")]
    public required PaymentMeansCode PaymentMeansTypeCode { get; set; }

    /// <summary>
    /// BT-82<br/>
    /// Das in Textform ausgedrückte erwartete oder genutzte Zahlungsmittel.
    /// </summary>
    [Field("BT-82")]
    public Text? PaymentMeansText { get; set; }

    /// <summary>
    /// BT-83<br/>
    /// Ein Textwert, der zur Verknüpfung der Zahlung mit der vom Verkäufer ausgestellten Rechnung verwendet wird.
    /// </summary>
    /// <remarks>
    /// Die Angabe eines Verwendungszwecks hilft dem Verkäufer bei der Zuweisung einer eingehenden Zahlung zum jeweiligen Zahlungsprozess.Wenn Remittance information in der Rechnung übermittelt wurde, sollte diese daher bei der Zahlung genutzt werden.
    /// </remarks>
    [Field("BT-83")]
    public Text? RemittanceInformation { get; set; }

    /// <summary>
    /// BG-17<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über das Bankkonto geben, auf das die Überweisung zu leisten ist.
    /// </summary>
    [Field("BG-17")]
    public CreditTransfer[] CreditTransfer { get; set; } = [];

    /// <summary>
    /// BG-18<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über die für die Zahlung genutzte Karte enthalten.
    /// </summary>
    [Field("BG-18")]
    public PaymentCardInformation? PaymentCardInformation { get; set; }

    /// <summary>
    /// BG-19<br/>
    /// Eine Gruppe von Informationselementen, die spezifische Informationen über die vorgesehene Lastschrift geben.
    /// </summary>
    [Field("BG-19")]
    public DirectDebit? DirectDebit { get; set; }
}
