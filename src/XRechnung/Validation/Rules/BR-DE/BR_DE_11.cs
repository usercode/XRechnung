namespace XRechnung.Validation;

public class BR_DE_11 : BR_S
{
    public override string ID => "BR-DE-11";

    public override string Description => "Das Element \"Deliver to post code\" (BT-78) muss übermittelt werden, wenn die Gruppe \"DELIVER TO ADDRESS\" (BG-15) übermittelt wird.";

    public override bool Validate(Invoice invoice)
    {
        if (invoice.DeliveryInformation?.DeliverToAddress == null)
        {
            return true;
        }

        return invoice.DeliveryInformation.DeliverToAddress.PostCode?.Value.HasValue() is true;
    }
}
