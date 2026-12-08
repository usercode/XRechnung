using System.Globalization;
using System.Xml.Linq;
using XRechnung.Extensions;

namespace XRechnung.UBL;

public static class InvoiceWriter
{
    public static XDocument ToUblDocument(this Invoice invoice, bool skipValidation = false)
    {
        if (skipValidation == false)
        {
            invoice.Validate();
        }

        string invoiceTitle = "Invoice";

        if (invoice.InvoiceTypeCode == InvoiceTypeCode.CreditNote)
        {
            invoiceTitle = "CreditNote";
        }

        XDocument document = new XDocument(new XElement(UblNamespaces.Invoice + invoiceTitle,
            new XAttribute(XNamespace.Xmlns + "ubl", UblNamespaces.Invoice),
            new XAttribute(XNamespace.Xmlns + "cbc", UblNamespaces.CommonBasicComponents),
            new XAttribute(XNamespace.Xmlns + "cac", UblNamespaces.CommonAggregateComponents),
            invoice.ProcessControl.SpecificationIdentifier.ToCBC("CustomizationID"),
            invoice.ProcessControl.BusinessProcessType.ToCBC("ProfileID"),
            invoice.InvoiceNumber.ToCBC("ID"),
            invoice.IssueDate.ToCBC("IssueDate"),
            invoice.PaymentDueDate?.ToCBC("DueDate"),
            invoice.InvoiceTypeCode.ToCBC("InvoiceTypeCode"),
            invoice.InvoiceNotes.Select(x => x.ToCAC("Note")),
            invoice.CurrencyCode.ToCBC("DocumentCurrencyCode"),
            invoice.BuyerReference.ToCBC("BuyerReference"),
            invoice.DeliveryInformation?.Period?.ToCAC("InvoicePeriod"),
            invoice.SalesOrderReference != null || invoice.PurchaseOrderReference != null ?
                        XElement.CAC("OrderReference", 
                                invoice.PurchaseOrderReference?.ToCBC("ID").WhenNullThen(XElement.CBC("ID", "NA")),
                                invoice.SalesOrderReference?.ToCBC("SalesOrderID")) : null,
            invoice.PrecedingInvoiceReference.Select(x => x.ToCAC("BillingReference")),
            invoice.ContractReference?.ToCBC("ID").SurroundWithCAC("ContractDocumentReference"),
            invoice.ReceivingAdviceReference?.ToCBC("ID").SurroundWithCAC("ReceivingAdviceReference"),
            invoice.DespatchAdviceReference?.ToCBC("ID").SurroundWithCAC("DespatchAdviceReference"),
            invoice.InvoicedObjectIdentifier?.ToCBC("ID").SurroundWithCAC("AdditionalDocumentReference"),
            invoice.ProjectReference?.ToCBC("ID").SurroundWithCAC("ProjectReference"),
            invoice.BuyerAccountingReference?.ToCBC("ID").SurroundWithCAC("AccountingCost"),
            invoice.Seller.ToCAC("AccountingSupplierParty", invoice.PaymentInstructions.DirectDebit),
            invoice.Buyer.ToCAC("AccountingCustomerParty"),
            invoice.Payee?.ToCAC("PayeeParty"),
            invoice.SellerTaxRepresentativeParty?.ToCAC("TaxRepresentativeParty"),
            invoice.DeliveryInformation?.ToCAC("Delivery"),
            invoice.PaymentInstructions.ToCAC("PaymentMeans"),
            invoice.PaymentTerms?.ToCBC("Note").SurroundWithCAC("PaymentTerms"),
            invoice.DocumentLevelAllowances.Select(x => x.ToCAC("AllowanceCharge")),
            invoice.DocumentLevelCharges.Select(x => x.ToCAC("AllowanceCharge")),
            invoice.VATBreakdowns.ToCAC("TaxTotal"),
            invoice.DocumentTotals.ToCAC("LegalMonetaryTotal"),
            invoice.InvoiceLines.Select(line => line.ToCAC("InvoiceLine"))
        ));

        return document;
    }
    
    private static XElement? SurroundWithCAC(this XElement? element, string name)
    {
        if (element == null)
        {
            return null;
        }

        return XElement.CAC(name, element);
    }

    private static XElement WhenNullThen(this XElement? element, XElement alternativeElement)
    {
        if (element == null)
        {
            return alternativeElement;
        }

        return element;
    }

    private static XAttribute ToAttribute(this string value, string name)
    {
        return new XAttribute(name, value);
    }

    private static XElement ToCBC(this Date date, string name)
    {
        return XElement.CBC(name, date.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    private static XElement ToCBC(this CurrencyCode currencyCode, string name)
    {
        return XElement.CBC(name, currencyCode.Value);
    }

    private static XElement ToCBC(this Text text, string name)
    {
        return XElement.CBC(name, text.Value);
    }

    private static XElement ToCBC(this Amount amount, string name)
    {
        return XElement.CBC(name, 
            amount.CurrencyCode.Value.ToAttribute("currencyID"),
            amount.Value.ToString("0.00############################", CultureInfo.InvariantCulture));
    }

    private static XElement ToCBC(this UnitPriceAmount amount, string name)
    {
        return XElement.CBC(name,
            amount.CurrencyCode.Value.ToAttribute("currencyID"),
            amount.Value.ToString(CultureInfo.InvariantCulture));
    }

    private static XElement ToCBC(this Quantity quantity, string name)
    {
        return XElement.CBC(name,
            quantity.UnitCode.Value.ToAttribute("unitCode"),
            quantity.Value.ToString(CultureInfo.InvariantCulture));
    }

    private static XElement ToCBC(this Code code, string name)
    {
        return XElement.CBC(name, code.Value);
    }

    private static XElement ToCBC(this Percentage percentage, string name)
    {
        return XElement.CBC(name, percentage.Value.ToString(CultureInfo.InvariantCulture));
    }

    private static XElement ToCBC(this DocumentReference documentReference, string name)
    {
        return XElement.CBC(name, documentReference.Value);
    }

    private static XElement ToCBC(this Identifier identifier, string name)
    {
        return XElement.CBC(name,
                            identifier.SchemeIdentifier?.ToAttribute("schemeID"),
                            identifier.Value);
    }

    private static XElement ToCAC(this SellerTaxRepresentativeParty party, string name)
    {
        return XElement.CAC(name,                            
                            party.Name.ToCBC("Name").SurroundWithCAC("PartyName"),
                            party.PostalAddress.ToCAC("PostalAddress"),
                            XElement.CAC("PartyTaxScheme", 
                                        party.VATIdentifier.ToCBC("CompanyID"),
                                        XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT")))
                            );
    }

    private static XElement ToCAC(this SellerTaxRepresentativePostalAddress postalAddress, string name)
    {
        return XElement.CAC(name,
                            postalAddress.AddressLine1?.ToCBC("StreetName"),
                            postalAddress.AddressLine2?.ToCBC("AdditionalStreetName"),
                            postalAddress.City?.ToCBC("CityName"),
                            postalAddress.PostalCode?.ToCBC("PostalZone"),
                            postalAddress.AddressLine3?.ToCBC("Line").SurroundWithCAC("AddressLine"),
                            postalAddress.CountryCode.ToCBC("IdentificationCode").SurroundWithCAC("Country")
                            );
    }

    private static XElement ToCAC(this Seller seller, string name, DirectDebit? directDebit = null)
    {
        List<XElement?> elements =
        [
            seller.ElectronicAddress.ToCBC("EndpointID"),
            directDebit?.BankAssignedCreditorIdentifier?.ToCBC("ID").SurroundWithCAC("PartyIdentification"),
            seller.TradingName?.ToCBC("Name").SurroundWithCAC("PartyName"),
            seller.PostalAddress.ToCAC(),
        ];

        if (seller.VATIdentifier != null)
        {
            elements.Add(XElement.CAC("PartyTaxScheme",
                                    seller.VATIdentifier.ToCBC("CompanyID"),
                                    XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT"))
            ));
        }

        if (seller.TaxRegistrationIdentifier != null)
        {
            elements.Add(XElement.CAC("PartyTaxScheme",
                                    seller.TaxRegistrationIdentifier.ToCBC("CompanyID"),
                                    XElement.CAC("TaxScheme", XElement.CBC("ID", "FC"))
            ));
        }

        elements.Add(XElement.CAC("PartyLegalEntity", 
                                    seller.Name.ToCBC("RegistrationName"),
                                    seller.LegalRegistrationIdentifier?.ToCBC("CompanyID")
                                    ));

        elements.Add(seller.Contact.ToCAC());

        return XElement.CAC(name, XElement.CAC("Party", elements));
    }

    private static XElement ToCAC(this SellerPostalAddress postalAddress)
    {
        return XElement.CAC("PostalAddress",
                        postalAddress.AddressLine1?.ToCBC("StreetName"),
                        postalAddress.AddressLine2?.ToCBC("AdditionalStreetName"),
                        postalAddress.City.ToCBC("CityName"),
                        postalAddress.PostCode.ToCBC("PostalZone"),
                        postalAddress.CountryCode.ToCBC("IdentificationCode").SurroundWithCAC("Country")
                        );
    }

    private static XElement ToCAC(this SellerContact contact)
    {
        return XElement.CAC("Contact",
                            contact.Name.ToCBC("Name"),
                            contact.TelephoneNumber.ToCBC("Telephone"),
                            contact.EmailAddress.ToCBC("ElectronicMail")
        );
    }

    private static XElement ToCAC(this Buyer buyer, string name)
    {
        List<XElement?> elements =
        [
            buyer.ElectronicAddress.ToCBC("EndpointID"),
            buyer.Identifier?.ToCBC("ID").SurroundWithCAC("PartyIdentification"),
            buyer.TradingName?.ToCBC("Name").SurroundWithCAC("PartyName"),
            buyer.PostalAddress.ToCAC(),
        ];

        if (buyer.VATIdentifier != null)
        {
            elements.Add(XElement.CAC("PartyTaxScheme",
                            buyer.VATIdentifier.ToCBC("CompanyID"),
                            XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT"))
                            ));
        }

        elements.Add(XElement.CAC("PartyLegalEntity",
                                   buyer.Name.ToCBC("RegistrationName"),
                                   buyer.LegalRegistrationIdentifier?.ToCBC("CompanyID")
                                   ));

        elements.Add(buyer.Contact?.ToCAC());
        
        return XElement.CAC(name, XElement.CAC("Party", elements));
    }

    private static XElement ToCAC(this BuyerPostalAddress postalAddress)
    {
        return XElement.CAC("PostalAddress",
                            postalAddress.AddressLine1?.ToCBC("StreetName"),
                            postalAddress.AddressLine2?.ToCBC("AdditionalStreetName"),
                            postalAddress.City.ToCBC("CityName"),
                            postalAddress.PostCode.ToCBC("PostalZone"),
                            postalAddress.CountryCode.ToCBC("IdentificationCode").SurroundWithCAC("Country")
                            );
    }

    private static XElement ToCAC(this BuyerContact contact)
    {
        return XElement.CAC("Contact",
                            contact.Name?.ToCBC("Name"),
                            contact.TelephoneNumber?.ToCBC("Telephone"),
                            contact.EmailAddress?.ToCBC("ElectronicMail")
                            );
    }

    private static XElement ToCAC(this DeliveryInformation deliveryInformation, string name)
    {
        var elements = new List<XElement?>
        {
            deliveryInformation.ActualDeliveryDate?.ToCBC("ActualDeliveryDate")
        };

        if (deliveryInformation.DeliverToLocationIdentifier != null || deliveryInformation.DeliverToAddress != null)
        {
            var el = new List<XElement?>();

            if (deliveryInformation.DeliverToLocationIdentifier != null)
            {
                el.Add(deliveryInformation.DeliverToLocationIdentifier.ToCBC("ID"));
            }

            if (deliveryInformation.DeliverToAddress != null)
            {
                el.Add(XElement.CAC("Address",
                                deliveryInformation.DeliverToAddress.AddressLine1?.ToCBC("StreetName"),
                                deliveryInformation.DeliverToAddress.AddressLine2?.ToCBC("AdditionalStreetName"),
                                deliveryInformation.DeliverToAddress.City.ToCBC("CityName"),
                                deliveryInformation.DeliverToAddress.PostCode.ToCBC("PostalZone"),
                                deliveryInformation.DeliverToAddress.AddressLine3?.ToCBC("Line").SurroundWithCAC("AddressLine"),
                                deliveryInformation.DeliverToAddress.CountryCode.ToCBC("IdentificationCode").SurroundWithCAC("Country")
                                ));
            }

            elements.Add(XElement.CAC("DeliveryLocation", el));
        }

        elements.Add(deliveryInformation.DeliverToPartyName?.ToCBC("Name")
                                                            .SurroundWithCAC("PartyName")
                                                            .SurroundWithCAC("DeliveryParty"));

        return XElement.CAC(name, elements);
    }

    private static XElement ToCAC(this Payee payee, string name)
    {        
        return XElement.CAC(name,
                            payee.Identifier?.ToCBC("ID").SurroundWithCAC("PartyIdentification"),
                            payee.Name.ToCBC("Name").SurroundWithCAC("PartyName"),
                            payee.LegalRegistrationIdentifier?.ToCBC("CompanyID").SurroundWithCAC("PartyLegalEntity")
                            );
    }

    private static XElement ToCAC(this PaymentInstructions paymentInstructions, string name)
    {
        return XElement.CAC(name, 
        [
                             XElement.CBC("PaymentMeansCode",                         
                                        paymentInstructions.PaymentMeansText?.Value.ToAttribute("name"),
                                        paymentInstructions.PaymentMeansTypeCode.Value),
                             paymentInstructions.RemittanceInformation?.ToCBC("PaymentID"),
                             paymentInstructions.CreditTransfer.Select(x => x.ToCAC("PayeeFinancialAccount")),
                             paymentInstructions.PaymentCardInformation?.ToCAC("CardAccount"),
                             paymentInstructions.DirectDebit?.ToCAC("PaymentMandate")
        ]);
    }

    private static XElement ToCAC(this CreditTransfer creditTransfer, string name)
    {
        return XElement.CAC(name,
                            creditTransfer.AccountIdentifier.ToCBC("ID"),
                            creditTransfer.AccountName?.ToCBC("Name"),
                            creditTransfer.ServiceProviderIdentifier?.ToCBC("ID").SurroundWithCAC("FinancialInstitutionBranch")
                            );
    }
    
    private static XElement ToCAC(this PaymentCardInformation paymentCardInformation, string name)
    {
        return XElement.CAC(name,
                            paymentCardInformation.PrimaryAccountNumber.ToCBC("PrimaryAccountNumberID"),
                            XElement.CBC("NetworkID", "NA"),
                            paymentCardInformation.HolderName?.ToCBC("HolderName")
                            );
    }

    private static XElement ToCAC(this DirectDebit directDebit, string name)
    {
        return XElement.CAC(name,
                            directDebit.MandateReferenceIdentifier.ToCBC("ID"),
                            directDebit.DebitedAccountIdentifier.ToCBC("ID").SurroundWithCAC("PayerFinancialAccount")
                            );
    }

    private static XElement ToCAC(this InvoiceLinePeriod period, string name)
    {
        return XElement.CAC(name,
                                period.StartDate?.ToCBC("StartDate"),
                                period.EndDate?.ToCBC("EndDate"));
    }

    private static XElement ToCAC(this InvoiceLine line, string name)
    {
        return XElement.CAC(name, 
                            line.Identifier.ToCBC("ID"),
                            line.Note?.ToCBC("Note"),
                            line.Quantity.ToCBC("InvoicedQuantity"),
                            line.NetAmount.ToCBC("LineExtensionAmount"),
                            line.Period?.ToCAC("InvoicePeriod"),
                            line.PurchaseOrderLineReference?.ToCBC("LineID").SurroundWithCAC("OrderLineReference"),
                            line.InvoicedObjectIdentifier != null ? XElement.CAC("DocumentReference", 
                                                                            line.InvoicedObjectIdentifier.ToCBC("ID"), 
                                                                            XElement.CBC("DocumentTypeCode", 130)) : null,
                            XElement.CAC("Item",
                                line.Item.Description?.ToCBC("Description"),
                                line.Item.Name.ToCBC("Name"),
                                line.Item.BuyersIdentifier?.ToCBC("ID").SurroundWithCAC("BuyersItemIdentification"),
                                line.Item.SellersIdentifier?.ToCBC("ID").SurroundWithCAC("SellersItemIdentification"),
                                line.Item.StandardIdentifier?.ToCBC("ID").SurroundWithCAC("StandardItemIdentification"),
                                line.Item.CountryOfOrigin?.ToCBC("IdentificationCode").SurroundWithCAC("OriginCountry"),
                                line.Item.ClassificationIdentifier.Select(x => XElement.CAC("CommodityClassification", XElement.CBC("ItemClassificationCode", x.SchemeIdentifier?.ToAttribute("listID"), x.Value))),
                                XElement.CAC("ClassifiedTaxCategory",
                                    line.VATInformations.VATCategoryCode.ToCBC("ID"),
                                    line.VATInformations.VATRate.ToCBC("Percent"),
                                    XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT"))),
                                line.Item.Attributes.Select(x => XElement.CAC("AdditionalItemProperty", 
                                                                                    x.Name.ToCBC("Name"), 
                                                                                    x.Value.ToCBC("Value")))
                                ),
                            XElement.CAC("Price",
                                line.PriceDetails.ItemNetPrice.ToCBC("PriceAmount"),
                                line.PriceDetails.ItemPriceBaseQuantity?.ToCBC("BaseQuantity")
                            ));
    }

    private static XElement ToCAC(this DocumentTotals documentTotals, string name)
    {
        return XElement.CAC(name, 
            [
                documentTotals.SumOfInvoiceLineNetAmount.ToCBC("LineExtensionAmount"),
                documentTotals.SumOfAllowancesOnDocumentLevel?.ToCBC("AllowanceTotalAmount"),
                documentTotals.SumOfChargesOnDocumentLevel?.ToCBC("ChargeTotalAmount"),
                documentTotals.InvoiceTotalAmountWithoutVAT.ToCBC("TaxExclusiveAmount"),
                documentTotals.InvoiceTotalVATAmount?.ToCBC("TaxTotal"),
                documentTotals.InvoiceTotalAmountWithVAT.ToCBC("TaxInclusiveAmount"),
                documentTotals.PaidAmount?.ToCBC("PrepaidAmount"),
                documentTotals.AmountDueForPayment.ToCBC("PayableAmount")
            ]);
    }

    private static XElement ToCAC(this InvoiceNote invoiceNote, string name)
    {
        if (invoiceNote.SubjectCode != null)
        {
            return XElement.CBC(name, $"#{invoiceNote.SubjectCode.Value}#{invoiceNote.Note.Value}");
        }
        else
        {
            return invoiceNote.Note.ToCBC(name);
        }
    }

    private static XElement ToCAC(this InvoicePeriod period, string name)
    {
        return XElement.CAC(name,
                                period.StartDate?.ToCBC("StartDate"),
                                period.EndDate?.ToCBC("EndDate"));
    }

    private static XElement ToCAC(this PrecedingInvoiceReference reference, string name)
    {
        return XElement.CAC(name,
                            XElement.CAC("InvoiceDocumentReference",
                                reference.InvoiceReference.ToCBC("ID"),
                                reference.InvoiceIssueDate?.ToCBC("IssueDate")));
    }

    private static XElement ToCAC(this IEnumerable<VATBreakdown> vatBreakdowns, string name)
    {
        return XElement.CAC(name,
                            Amount.EUR(vatBreakdowns.Sum(vatBreakdown => vatBreakdown.TaxAmount.Value)).ToCBC("TaxAmount"),
                            vatBreakdowns.Select(vatBreakdown => 
                                XElement.CAC("TaxSubtotal",
                                    vatBreakdown.TaxableAmount.ToCBC("TaxableAmount"),
                                    vatBreakdown.TaxAmount.ToCBC("TaxAmount"),           
                                    XElement.CAC("TaxCategory",
                                        vatBreakdown.VATCategoryCode.ToCBC("ID"),
                                        vatBreakdown.VATCategoryRate.ToCBC("Percent"),
                                        XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT"))
                                    )
                                )
                            )
        );
    }

    private static XElement ToCAC(this IAllowanceCharge allowanceCharge, string name)
    {
        bool chargeIndicator = allowanceCharge is DocumentLevelCharges;

        return XElement.CAC(name,
                            XElement.CBC("ChargeIndicator", chargeIndicator),
                            allowanceCharge.ReasonCode?.ToCBC("AllowanceChargeReasonCode"),
                            allowanceCharge.Reason?.ToCBC("AllowanceChargeReason"),
                            allowanceCharge.Percentage?.ToCBC("MultiplierFactorNumeric"),
                            allowanceCharge.Amount.ToCBC("Amount"),
                            allowanceCharge.BaseAmount?.ToCBC("BaseAmount"),
                            XElement.CAC("TaxCategory",
                                    allowanceCharge.VATCategoryCode.ToCBC("ID"),
                                    allowanceCharge.VATRate.ToCBC("Percent"),
                                    XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT"))
                                    )
                            );
    }
}
