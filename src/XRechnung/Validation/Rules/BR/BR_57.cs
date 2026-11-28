namespace XRechnung.Validation;

public class BR_57 : BR
{
    public override string ID => "BR_57";

    public override string Description => "Jede Lieferadresse \"DELIVER TO ADDRESS\" (BG-15) muss einen entsprechenden Ländercode \"Deliver to country code\" (BT-80) enthalten.";

    public override string Context => RuleContext.DeliverToAddress;

    public override string Element => "BT-80";

    public override bool Validate(Invoice invoice)
    {
        return invoice.DeliveryInformation?.DeliverToAddress?.CountryCode.Value.HasValue() is not false;
    }
}
