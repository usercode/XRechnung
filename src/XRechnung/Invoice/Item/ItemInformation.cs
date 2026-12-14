namespace XRechnung;

/// <summary>
/// Eine Gruppe von Informationselementen, die Informationen über die in Rechnung gestellten Waren und Dienstleistungen enthalten.
/// </summary>
public class ItemInformation
{
    /// <summary>
    /// BT-153<br/>
    /// Ein Name des Postens.
    /// </summary>
    [Field("BT-153")]
    public required Text Name { get; set; }

    /// <summary>
    /// BT-154<br/>
    /// Eine Beschreibung des Postens.
    /// </summary>
    /// <remarks>
    /// Hier kann der Posten detaillierter beschrieben werden als im Namen.
    /// </remarks>
    [Field("BT-154")]
    public Text? Description { get; set; }

    /// <summary>
    /// BT-155<br/>
    /// Eine dem Posten vom Verkäufer zugewiesene Kennung.
    /// </summary>
    [Field("BT-155")]
    public Identifier? SellersIdentifier { get; set; }

    /// <summary>
    /// BT-156<br/>
    /// Eine dem Posten vom Erwerber zugewiesene Kennung.
    /// </summary>
    [Field("BT-156")]
    public Identifier? BuyersIdentifier { get; set; }

    /// <summary>
    /// BT-157<br/>
    /// Eine auf einem registrierten Schema basierende Postenkennung.
    /// </summary>
    [Field("BT-157")]
    public Identifier? StandardIdentifier { get; set; }

    /// <summary>
    /// BT-158<br/>
    /// Ein Code für die Klassifizierung des Postens nach Typ bzw. Art oder Wesen bzw. Beschaffenheit.
    /// </summary>
    [Field("BT-158")]
    public ItemClassification[] ClassificationIdentifier { get; set; } = [];

    /// <summary>
    /// BT-159<br/>
    /// Der Ländercode, der das Land angibt, aus dem die Ware stammt oder in dem die Dienstleistung erbracht wird.
    /// </summary>
    [Field("BT-159")]
    public CountryCode? CountryOfOrigin { get; set; }

    /// <summary>
    /// Eine Gruppe von Informationselementen, die Informationen über die Eigenschaften der in Rechnung gestellten Waren und Dienstleistungen enthalten.
    /// </summary>
    public ItemAttribute[] Attributes { get; set; } = [];

}
