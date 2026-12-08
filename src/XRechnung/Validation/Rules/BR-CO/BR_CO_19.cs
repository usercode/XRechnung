namespace XRechnung.Validation;

public class BR_CO_19 : BR_CO
{
    public override string ID => "BR-CO-19";

    public override string Description => "Wenn die Gruppe \"INVOICING PERIOD\" (BG-14) verwendet wird, müssen entweder das Element \"Invoicing period start date\" (BT-73) oder das Element \"Invoicing period end date\" (BT-74) oder beide gefüllt sein.";

    public override string Context => RuleContext.InvoicePeriod;

    public override string Element => "BT-73 / BT-74";

    public override bool Validate(Invoice invoice)
    {
        if (invoice.DeliveryInformation?.Period == null)
        {
            return true;
        }

        return invoice.DeliveryInformation.Period.StartDate != null || invoice.DeliveryInformation.Period.EndDate != null;
    }
}
