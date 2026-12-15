namespace XRechnung;

/// <summary>
/// Electronic Address Scheme code list
/// <br /><br />
/// Die Codeliste basiert auf der Codeliste EAS (Electronic Address Scheme) der Connecting Europe Facility (CEF) und bildet alle Einträge dieser Codeliste, inkl. der als "Deprecated" bezeichneten Einträge, ab. Sie ist konform zur DIN EN16931-1 und zu dem darauf basierenden Standard XRechnung. Sie enthält zudem Einträge, die nur in Verbindung mit der Extension XRechnung zu nutzen sind. Diese Einträge beginnen mit den Initialen XR. Des Weiteren enthält sie alle Einträge, die für die Nutzung im Kontext des Standards XBestellung benötigt werden.
/// <br /><br />
/// https://www.xrepository.de/details/urn:xoev-de:kosit:codeliste:eas_5
/// </summary>
public record class ElectronicAddress : Identifier
{
    /// <summary>
    /// Electronic mail
    /// </summary>
    /// <remarks>
    /// SMTP email
    /// </remarks>
    public static ElectronicAddress ElectronicMail(string value) => new() { Value = value, SchemeIdentifier = "EM" };

    /// <summary>
    /// EAN Location Code / Global Location Number (GLN)
    /// </summary>
    public static ElectronicAddress EanLocationCode(string value) => new() { Value = value, SchemeIdentifier = "0088" };

    /// <summary>
    /// Leitweg-ID
    /// </summary>
    /// <remarks>
    /// Replaces 9958
    /// </remarks>
    public static ElectronicAddress LeitwegId(string value) => new() { Value = value, SchemeIdentifier = "0204" };

    /// <summary>
    /// Germany VAT number
    /// </summary>
    public static ElectronicAddress GermanyVatNumber(string value) => new() { Value = value, SchemeIdentifier = "9930" };

}
