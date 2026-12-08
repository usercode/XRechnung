namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die Informationen über den für die Rechnungsposition maßgeblichen Abrechnungszeitraum enthalten.
/// </summary>
public class InvoiceLinePeriod
{
    /// <summary>
    /// Das Datum, an dem der Abrechnungszeitraum der betreffenden Rechnungsposition beginnt.
    /// </summary>
    [Field("BT-134")]
    public Date? StartDate { get; set; }

    /// <summary>
    /// Das Datum, an dem der Abrechnungszeitraum der betreffenden Rechnungsposition endet.
    /// </summary>
    [Field("BT-135")]
    public Date? EndDate { get; set; }
}
