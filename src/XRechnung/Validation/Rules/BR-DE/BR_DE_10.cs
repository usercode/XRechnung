namespace XRechnung.Validation;

public class BR_DE_10 : BR_S
{
    public override string ID => "BR-DE-10";

    public override string Description => "Das Element \"Deliver to city\" (BT-77) muss übermittelt werden, wenn die Gruppe \"DELIVER TO ADDRESS\" (BG-15) übermittelt wird.";

    public override bool Validate(Invoice invoice)
    {
        if (invoice.DeliveryInformation?.DeliverToAddress == null)
        {
            return true;
        }

        return invoice.DeliveryInformation.DeliverToAddress.City?.Value.HasValue() is true;
    }
}
