namespace XRechnung;

/// <summary>
/// Invoice
/// </summary>
public partial class Invoice
{
    /// <summary>
    /// BT-1<br/>
    /// Eine eindeutige Kennung der Rechnung, die diese im System des Verkäufers identifiziert.
    /// </summary>
    /// <remarks>Anmerkung: Es ist kein „identification scheme“ zu verwenden.</remarks>
    [Field("BT-1")]
    public required Identifier InvoiceNumber { get; set; }

    /// <summary>
    /// BT-2<br/>
    /// Das Datum, an dem die Rechnung ausgestellt wurde.
    /// </summary>
    [Field("BT-2")]
    public required Date IssueDate { get; set; }

    /// <summary>
    /// BT-3<br/>
    /// Ein Code, der den Funktionstyp der Rechnung angibt.
    /// </summary>
    [Field("BT-3")]
    public required InvoiceTypeCode InvoiceTypeCode { get; set; }

    /// <summary>
    /// BT-5<br/>
    /// Die Währung, in der alle Rechnungsbeträge angegeben werden, ausgenommen ist der Umsatzsteuer-Gesamtbetrag, der in der Abrechnungswährung anzugeben ist.
    /// </summary>
    /// <remarks>
    /// Nur eine Währung ist in der Rechnung zu verwenden, der "Invoice total VAT amount in accounting currency" (BT-111) ist in der Abrechnungswährung auszuweisen. Die gültigen Währungen sind bei der ISO 4217 „Codes for the representation of currencies and funds“ registriert.Nur die Alpha - 3 - Darstellung darf verwendet werden.
    /// </remarks>
    [Field("BT-5")]
    public required CurrencyCode CurrencyCode { get; set; }

    /// <summary>
    /// BT-7<br/>
    /// Das Datum, zu dem die Umsatzsteuer für den Verkäufer und für den Erwerber abrechnungsrelevant wird.
    /// </summary>
    /// <remarks>
    /// Die Anwendung von "Value added tax point date" (BT-7) und "Value added tax point date code" (BT-8) schließen sich gegenseitig aus.
    /// </remarks>
    [Field("BT-7")]
    public Date? VATPointDate { get; set; }
    
    /// <summary>
    /// BT-8<br/>
    /// Ein Code für den Zeitpunkt, an dem die Umsatzsteuer für den Erwerber und den Verkäufer in der Buchführung nachzuweisen ist.
    /// </summary>
    /// <remarks>
    /// Das Informationselement "Value added tax point date code" (BT-8) wird verwendet, wenn das Informationselement "Value added tax point date" (BT-7) zum Zeitpunkt der Rechnungsstellung noch nicht bekannt ist.
    /// </remarks>
    [Field("BT-8")]
    public VATPointDateCode? VATPointDateCode { get; set; }
    
    /// <summary>
    /// BT-9<br/>
    /// Das Fälligkeitsdatum des Rechnungsbetrages.
    /// </summary>
    /// <remarks>
    /// Das Fälligkeitsdatum stellt das Fälligkeitsdatum der Nettozahlung dar. Für Teilzahlungen ist dies der Zeitpunkt der ersten Zahlung.Die zugehörige Beschreibung von komplexeren Zahlungsbedingungen kann im Element "Payment terms" (BT-20) übergeben werden.
    /// </remarks>
    [Field("BT-9")]
    public Date? PaymentDueDate { get; set; }

    /// <summary>
    /// BT-10<br/>
    /// Ein vom Erwerber zugewiesener und für interne Lenkungszwecke benutzter Bezeichner.
    /// </summary>
    /// <remarks>
    /// Im Rahmen des Steuerungsprojekts eRechnung ist mit der so genannten Leitweg-ID eine Zuordnungsmöglichkeit entwickelt worden, deren verbindliche Nutzung von Bund und mehreren Ländern vorgegebenwird.Die Leitweg-ID ist prinzipiell für Bund, Länder und Kommunen einsetzbar(B2G, G2G).Für die Darstellung der Leitweg-ID wird das in XRechnung verpflichtende Feld Buyer Reference benutzt.
    /// </remarks>
    [Field("BT-10")]
    public required Text BuyerReference { get; set; }

    /// <summary>
    /// BT-11<br/>
    /// Die Kennung eines Projektes, auf das sich die Rechnung bezieht.
    /// </summary>
    [Field("BT-11")]
    public DocumentReference? ProjectReference { get; set; }

    /// <summary>
    /// BT-12<br/>
    /// Eine eindeutige Bezeichnung des Vertrages (z. B. Vertragsnummer).
    /// </summary>
    [Field("BT-12")]
    public DocumentReference? ContractReference { get; set; }

    /// <summary>
    /// BT-13<br/>
    /// Eine vom Erwerber ausgegebene Kennung für eine referenzierte Bestellung
    /// </summary>
    [Field("BT-13")]
    public DocumentReference? PurchaseOrderReference { get; set; }

    /// <summary>
    /// BT-14<br/>
    /// Eine vom Verkäufer ausgegebene Kennung für einen referenzierten Auftrag.
    /// </summary>
    [Field("BT-14")]
    public DocumentReference? SalesOrderReference { get; set; }

    /// <summary>
    /// BT-15<br/>
    /// Eine Kennung für eine referenzierte Empfangsbestätigung.
    /// </summary>
    [Field("BT-15")]
    public DocumentReference? ReceivingAdviceReference { get; set; }

    /// <summary>
    /// BT-16<br/>
    /// Eine Kennung für eine referenzierte Versandanzeige.
    /// </summary>
    [Field("BT-16")]
    public DocumentReference? DespatchAdviceReference { get; set; }

    /// <summary>
    /// BT-18<br/>
    /// Eine vom Verkäufer angegebene Kennung für ein Objekt, auf das sich die Rechnung bezieht (z. B. Zählernummer, Telefonnummer, Kfz-Kennzeichen, versicherte Person, Abonnement-Nummer, Rufnummer).
    /// </summary>
    [Field("BT-18")]
    public Identifier? InvoicedObjectIdentifier { get; set; }

    /// <summary>
    /// BT-19<br/>
    /// Ein Textwert, der angibt, an welcher Stelle die betreffenden Daten in den Finanzkonten des Erwerbers zu buchen sind.
    /// </summary>
    [Field("BT-19")]
    public Text? BuyerAccountingReference { get; set; }

    /// <summary>
    /// BT-20<br/>
    /// Eine Textbeschreibung der Zahlungsbedingungen, die für den fälligen Zahlungsbetrag gelten (einschließlich Beschreibung möglicher Skontobedingungen). Dieses Informationselement kann mehrere Zeilen und mehrere Angaben zu Zahlungsbedingungen beinhalten und sowohl unstrukturierten als strukturierten Text enthalten.Der unstrukturierte Text darf dabei keine # enthalten.
    /// </summary>
    /// <example>#SKONTO#TAGE=14#PROZENT=2.25#BASISBETRAG=357.93#</example>
    [Field("BT-20")]
    public Text? PaymentTerms { get; set; }

    /// <summary>
    /// BG-1<br/>
    /// Eine Gruppe von Informationselementen für rechnungsrelevante Erläuterungen mit Hinweisen auf den Rechnungsbetreff.
    /// </summary>
    [Field("BG-1")]
    public InvoiceNote[] InvoiceNotes { get; set; } = [];

    /// <summary>
    /// BG-2<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über den Geschäftsprozess und für die Rechnung geltende Regeln enthalten.
    /// </summary>
    [Field("BG-2")]
    public ProcessControl ProcessControl { get; set; } = new ProcessControl();

    /// <summary>
    /// BG-3<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über eine oder mehrere vorausgegangene Rechnung(en) enthalten.
    /// </summary>
    [Field("BG-3")]
    public PrecedingInvoiceReference[] PrecedingInvoiceReference { get; set; } = [];

    /// <summary>
    /// BG-4<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über den Verkäufer enthalten.
    /// </summary>
    [Field("BG-4")]
    public required Seller Seller { get; set; }

    /// <summary>
    /// BG-7<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über den Erwerber enthalten.
    /// </summary>
    [Field("BG-7")]
    public required Buyer Buyer { get; set; }

    /// <summary>
    /// BG-10<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über den Zahlungsempfänger enthalten. Die Gruppe wird genutzt, wenn der Zahlungsempfänger nicht mit dem Verkäufer identisch ist.
    /// </summary>
    [Field("BG-10")]
    public Payee? Payee { get; set; }

    /// <summary>
    /// BG-11<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über den Steuervertreter des Verkäufers enthalten.
    /// </summary>
    [Field("BG-11")]
    public SellerTaxRepresentativeParty? SellerTaxRepresentativeParty { get; set; }

    /// <summary>
    /// BG-13<br/>
    /// Eine Gruppe von Informationselementen, die Informationen darüber enthalten, wo und wann die in Rechnung gestellten Waren und Dienstleistungen geliefert bzw.erbracht werden.
    /// </summary>
    [Field("BG-13")]
    public DeliveryInformation? DeliveryInformation { get; set; }

    /// <summary>
    /// BG-16<br/>
    /// Eine Gruppe von Informationselementen, die Informationen darüber enthalten, wie die Zahlung erfolgen soll.
    /// </summary>
    [Field("BG-16")]
    public required PaymentInstructions PaymentInstructions { get; set; }

    /// <summary>
    /// BG-20<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über Nachlässe enthalten, die für die Rechnung als Ganzes gelten.
    /// </summary>
    [Field("BG-20")]
    public DocumentLevelAllowances[] DocumentLevelAllowances { get; set; } = [];

    /// <summary>
    /// BG-21<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über Kosten, Zuschläge, und Steuern – ausgenommen die Umsatzsteuer – enthalten, die für die Rechnung als Ganzes gelten.
    /// </summary>
    [Field("BG-21")]
    public DocumentLevelCharges[] DocumentLevelCharges { get; set; } = [];

    /// <summary>
    /// BG-22<br/>
    /// Eine Gruppe von Informationselementen, die die monetären Gesamtbeträge der Rechnung enthalten.
    /// </summary>
    [Field("BG-22")]
    public required DocumentTotals DocumentTotals { get; set; }

    /// <summary>
    /// BG-23<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über die Umsatzsteueraufschlüsselung nach verschiedenen Kategorien, Steuersätzen und Ausnahmegründen enthalten.
    /// </summary>
    [Field("BG-23")]
    public required VATBreakdown[] VATBreakdowns { get; set; }

    /// <summary>
    /// BG-25<br/>
    /// Eine Gruppe von Informationselementen, die Informationen über einzelne Rechnungspositionen enthalten.
    /// </summary>
    [Field("BG-25")]
    public required InvoiceLine[] InvoiceLines { get; set; }
}
