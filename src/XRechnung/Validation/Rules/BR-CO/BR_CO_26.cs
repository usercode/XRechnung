namespace XRechnung.Validation;

public class BR_CO_26 : BR_CO
{
    public override string ID => "BR-CO-26";

    public override string Description => "Damit der Erwerber den Lieferanten automatisch identifizieren kann, muss die (i. d. R. vom Erwerber vergebene) Kennung des Verkäufers \"Seller identifier\" (BT-29), die von einer offiziellen Registrierstelle ausgegebene Kennung \"Seller legal registration identifier\" (BT-30) und / oder die Umsatzsteuer-Identifikationsnummer des Verkäufers \"Seller VAT identifier\" (BT-31) vorhanden sein.";

    public override string Context => RuleContext.Invoice;

    public override string Element => "BT-29 / BT-30 / BT-31";

    public override bool Validate(Invoice invoice)
    {
        return invoice.Seller?.Identifiers?.Length > 0 || invoice.Seller?.LegalRegistrationIdentifier != null || invoice.Seller?.VATIdentifier != null;
    }
}
