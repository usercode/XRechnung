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

        bool isCreditNote = invoice.InvoiceTypeCode == InvoiceTypeCode.CreditNote;

        XDocument document = new XDocument(new XElement(UblNamespaces.Invoice + (isCreditNote ? "CreditNote" : "Invoice")),
            new XAttribute(XNamespace.Xmlns + "ubl", isCreditNote ? UblNamespaces.CreditNote : UblNamespaces.Invoice),
            new XAttribute(XNamespace.Xmlns + "cbc", UblNamespaces.CommonBasicComponents),
            new XAttribute(XNamespace.Xmlns + "cac", UblNamespaces.CommonAggregateComponents),
            invoice.ProcessControl.SpecificationIdentifier.CBC("CustomizationID"),
            invoice.ProcessControl.BusinessProcessType.CBC("ProfileID"),
            invoice.InvoiceNumber.CBC("ID"),
            invoice.IssueDate.CBC("IssueDate"),
            invoice.PaymentDueDate?.CBC("DueDate"),
            invoice.InvoiceTypeCode.CBC(isCreditNote ?  "CreditNoteTypeCode" : "InvoiceTypeCode"),
            invoice.InvoiceNotes.Select(x => x.CAC("Note")),
            invoice.VATPointDate?.CBC("TaxPointDate"),
            invoice.CurrencyCode.CBC("DocumentCurrencyCode"),
            invoice.BuyerReference.CBC("BuyerReference"),
            invoice.DeliveryInformation?.Period?.CAC("InvoicePeriod", invoice.VATPointDateCode),
            invoice.SalesOrderReference != null || invoice.PurchaseOrderReference != null ?
                        XElement.CAC("OrderReference", 
                                invoice.PurchaseOrderReference?.CBC("ID") ?? XElement.CBC("ID", "NA"),
                                invoice.SalesOrderReference?.CBC("SalesOrderID")) : null,
            invoice.PrecedingInvoiceReference.Select(x => x.CAC("BillingReference")),
            invoice.ContractReference?.CBC("ID").SurroundWithCAC("ContractDocumentReference"),
            invoice.ReceivingAdviceReference?.CBC("ID").SurroundWithCAC("ReceivingAdviceReference"),
            invoice.DespatchAdviceReference?.CBC("ID").SurroundWithCAC("DespatchAdviceReference"),
            invoice.InvoicedObjectIdentifier?.CBC("ID").SurroundWithCAC("AdditionalDocumentReference"),
            invoice.ProjectReference?.CBC("ID").SurroundWithCAC("ProjectReference"),
            invoice.BuyerAccountingReference?.CBC("ID").SurroundWithCAC("AccountingCost"),
            invoice.Seller.CAC("AccountingSupplierParty", invoice.PaymentInstructions.DirectDebit),
            invoice.Buyer.CAC("AccountingCustomerParty"),
            invoice.Payee?.CAC("PayeeParty"),
            invoice.SellerTaxRepresentativeParty?.CAC("TaxRepresentativeParty"),
            invoice.DeliveryInformation?.CAC("Delivery"),
            invoice.PaymentInstructions.CAC("PaymentMeans"),
            invoice.PaymentTerms?.CBC("Note").SurroundWithCAC("PaymentTerms"),
            invoice.DocumentLevelAllowances.Select(x => x.CAC("AllowanceCharge")),
            invoice.DocumentLevelCharges.Select(x => x.CAC("AllowanceCharge")),
            invoice.VATBreakdowns.CAC("TaxTotal"),
            invoice.DocumentTotals.CAC("LegalMonetaryTotal"),
            invoice.InvoiceLines.Select(x => x.CAC(isCreditNote ? "CreditNoteLine" : "InvoiceLine", isCreditNote))
        );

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

    private static XAttribute ToAttribute(this string value, string name)
    {
        return new XAttribute(name, value);
    }

    private static XElement CBC(this Date date, string name)
    {
        return XElement.CBC(name, date.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    private static XElement CBC(this CurrencyCode currencyCode, string name)
    {
        return XElement.CBC(name, currencyCode.Value);
    }

    private static XElement CBC(this Text text, string name)
    {
        return XElement.CBC(name, text.Value);
    }

    private static XElement CBC(this Amount amount, string name)
    {
        return XElement.CBC(name, 
            amount.CurrencyCode.Value.ToAttribute("currencyID"),
            amount.Value.ToString("0.00############################", CultureInfo.InvariantCulture));
    }

    private static XElement CBC(this UnitPriceAmount amount, string name)
    {
        return XElement.CBC(name,
            amount.CurrencyCode.Value.ToAttribute("currencyID"),
            amount.Value.ToString(CultureInfo.InvariantCulture));
    }

    private static XElement CBC(this Quantity quantity, string name)
    {
        return XElement.CBC(name,
            quantity.UnitCode.Value.ToAttribute("unitCode"),
            quantity.Value.ToString(CultureInfo.InvariantCulture));
    }

    private static XElement CBC(this Code code, string name)
    {
        return XElement.CBC(name, code.Value);
    }

    private static XElement CBC(this Percentage percentage, string name)
    {
        return XElement.CBC(name, percentage.Value.ToString(CultureInfo.InvariantCulture));
    }

    private static XElement CBC(this DocumentReference documentReference, string name)
    {
        return XElement.CBC(name, documentReference.Value);
    }

    private static XElement CBC(this Identifier identifier, string name)
    {
        return XElement.CBC(name,
                            identifier.SchemeIdentifier?.ToAttribute("schemeID"),
                            identifier.Value);
    }

    private static XElement CAC(this SellerTaxRepresentativeParty party, string name)
    {
        return XElement.CAC(name,                            
                            party.Name.CBC("Name").SurroundWithCAC("PartyName"),
                            party.PostalAddress.CAC("PostalAddress"),
                            XElement.CAC("PartyTaxScheme", 
                                        party.VATIdentifier.CBC("CompanyID"),
                                        XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT")))
                            );
    }

    private static XElement CAC(this SellerTaxRepresentativePostalAddress postalAddress, string name)
    {
        return XElement.CAC(name,
                            postalAddress.AddressLine1?.CBC("StreetName"),
                            postalAddress.AddressLine2?.CBC("AdditionalStreetName"),
                            postalAddress.City?.CBC("CityName"),
                            postalAddress.PostalCode?.CBC("PostalZone"),
                            postalAddress.AddressLine3?.CBC("Line").SurroundWithCAC("AddressLine"),
                            postalAddress.CountryCode.CBC("IdentificationCode").SurroundWithCAC("Country")
                            );
    }

    private static XElement CAC(this Seller seller, string name, DirectDebit? directDebit)
    {
        List<XElement?> elements =
        [
            seller.ElectronicAddress.CBC("EndpointID"),
            directDebit?.BankAssignedCreditorIdentifier.CBC("ID").SurroundWithCAC("PartyIdentification"),
            seller.TradingName?.CBC("Name").SurroundWithCAC("PartyName"),
            seller.PostalAddress.CAC(),
        ];

        if (seller.VATIdentifier != null)
        {
            elements.Add(XElement.CAC("PartyTaxScheme",
                                    seller.VATIdentifier.CBC("CompanyID"),
                                    XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT"))
            ));
        }

        if (seller.TaxRegistrationIdentifier != null)
        {
            elements.Add(XElement.CAC("PartyTaxScheme",
                                    seller.TaxRegistrationIdentifier.CBC("CompanyID"),
                                    XElement.CAC("TaxScheme", XElement.CBC("ID", "FC"))
            ));
        }

        elements.Add(XElement.CAC("PartyLegalEntity", 
                                    seller.Name.CBC("RegistrationName"),
                                    seller.LegalRegistrationIdentifier?.CBC("CompanyID"),
                                    seller.AdditionalLegalInformation?.CBC("CompanyLegalForm")
                                    ));

        elements.Add(seller.Contact.CAC());

        return XElement.CAC(name, XElement.CAC("Party", elements));
    }

    private static XElement CAC(this SellerPostalAddress postalAddress)
    {
        return XElement.CAC("PostalAddress",
                        postalAddress.AddressLine1?.CBC("StreetName"),
                        postalAddress.AddressLine2?.CBC("AdditionalStreetName"),
                        postalAddress.City.CBC("CityName"),
                        postalAddress.PostCode.CBC("PostalZone"),
                        postalAddress.CountryCode.CBC("IdentificationCode").SurroundWithCAC("Country")
                        );
    }

    private static XElement CAC(this SellerContact contact)
    {
        return XElement.CAC("Contact",
                            contact.Name.CBC("Name"),
                            contact.TelephoneNumber.CBC("Telephone"),
                            contact.EmailAddress.CBC("ElectronicMail")
        );
    }

    private static XElement CAC(this Buyer buyer, string name)
    {
        List<XElement?> elements =
        [
            buyer.ElectronicAddress.CBC("EndpointID"),
            buyer.Identifier?.CBC("ID").SurroundWithCAC("PartyIdentification"),
            buyer.TradingName?.CBC("Name").SurroundWithCAC("PartyName"),
            buyer.PostalAddress.CAC(),
        ];

        if (buyer.VATIdentifier != null)
        {
            elements.Add(XElement.CAC("PartyTaxScheme",
                            buyer.VATIdentifier.CBC("CompanyID"),
                            XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT"))
                            ));
        }

        elements.Add(XElement.CAC("PartyLegalEntity",
                                   buyer.Name.CBC("RegistrationName"),
                                   buyer.LegalRegistrationIdentifier?.CBC("CompanyID")
                                   ));

        elements.Add(buyer.Contact?.CAC());
        
        return XElement.CAC(name, XElement.CAC("Party", elements));
    }

    private static XElement CAC(this BuyerPostalAddress postalAddress)
    {
        return XElement.CAC("PostalAddress",
                            postalAddress.AddressLine1?.CBC("StreetName"),
                            postalAddress.AddressLine2?.CBC("AdditionalStreetName"),
                            postalAddress.City.CBC("CityName"),
                            postalAddress.PostCode.CBC("PostalZone"),
                            postalAddress.CountryCode.CBC("IdentificationCode").SurroundWithCAC("Country")
                            );
    }

    private static XElement CAC(this BuyerContact contact)
    {
        return XElement.CAC("Contact",
                            contact.Name?.CBC("Name"),
                            contact.TelephoneNumber?.CBC("Telephone"),
                            contact.EmailAddress?.CBC("ElectronicMail")
                            );
    }

    private static XElement CAC(this DeliveryInformation deliveryInformation, string name)
    {
        var elements = new List<XElement?>
        {
            deliveryInformation.ActualDeliveryDate?.CBC("ActualDeliveryDate")
        };

        if (deliveryInformation.DeliverToLocationIdentifier != null || deliveryInformation.DeliverToAddress != null)
        {
            var el = new List<XElement?>();

            if (deliveryInformation.DeliverToLocationIdentifier != null)
            {
                el.Add(deliveryInformation.DeliverToLocationIdentifier.CBC("ID"));
            }

            if (deliveryInformation.DeliverToAddress != null)
            {
                el.Add(XElement.CAC("Address",
                                deliveryInformation.DeliverToAddress.AddressLine1?.CBC("StreetName"),
                                deliveryInformation.DeliverToAddress.AddressLine2?.CBC("AdditionalStreetName"),
                                deliveryInformation.DeliverToAddress.City.CBC("CityName"),
                                deliveryInformation.DeliverToAddress.PostCode.CBC("PostalZone"),
                                deliveryInformation.DeliverToAddress.AddressLine3?.CBC("Line").SurroundWithCAC("AddressLine"),
                                deliveryInformation.DeliverToAddress.CountryCode.CBC("IdentificationCode").SurroundWithCAC("Country")
                                ));
            }

            elements.Add(XElement.CAC("DeliveryLocation", el));
        }

        elements.Add(deliveryInformation.DeliverToPartyName?.CBC("Name")
                                                            .SurroundWithCAC("PartyName")
                                                            .SurroundWithCAC("DeliveryParty"));

        return XElement.CAC(name, elements);
    }

    private static XElement CAC(this Payee payee, string name)
    {        
        return XElement.CAC(name,
                            payee.Identifier?.CBC("ID").SurroundWithCAC("PartyIdentification"),
                            payee.Name.CBC("Name").SurroundWithCAC("PartyName"),
                            payee.LegalRegistrationIdentifier?.CBC("CompanyID").SurroundWithCAC("PartyLegalEntity")
                            );
    }

    private static XElement CAC(this PaymentInstructions paymentInstructions, string name)
    {
        return XElement.CAC(name, 
        [
                             XElement.CBC("PaymentMeansCode",                         
                                        paymentInstructions.PaymentMeansText?.Value.ToAttribute("name"),
                                        paymentInstructions.PaymentMeansTypeCode.Value),
                             paymentInstructions.RemittanceInformation?.CBC("PaymentID"),
                             paymentInstructions.CreditTransfer.Select(x => x.CAC("PayeeFinancialAccount")),
                             paymentInstructions.PaymentCardInformation?.CAC("CardAccount"),
                             paymentInstructions.DirectDebit?.CAC("PaymentMandate")
        ]);
    }

    private static XElement CAC(this CreditTransfer creditTransfer, string name)
    {
        return XElement.CAC(name,
                            creditTransfer.AccountIdentifier.CBC("ID"),
                            creditTransfer.AccountName?.CBC("Name"),
                            creditTransfer.ServiceProviderIdentifier?.CBC("ID").SurroundWithCAC("FinancialInstitutionBranch")
                            );
    }
    
    private static XElement CAC(this PaymentCardInformation paymentCardInformation, string name)
    {
        return XElement.CAC(name,
                            paymentCardInformation.PrimaryAccountNumber.CBC("PrimaryAccountNumberID"),
                            XElement.CBC("NetworkID", "NA"),
                            paymentCardInformation.HolderName?.CBC("HolderName")
                            );
    }

    private static XElement CAC(this DirectDebit directDebit, string name)
    {
        return XElement.CAC(name,
                            directDebit.MandateReferenceIdentifier.CBC("ID"),
                            directDebit.DebitedAccountIdentifier.CBC("ID").SurroundWithCAC("PayerFinancialAccount")
                            );
    }

    private static XElement CAC(this InvoiceLinePeriod period, string name)
    {
        return XElement.CAC(name,
                                period.StartDate?.CBC("StartDate"),
                                period.EndDate?.CBC("EndDate"));
    }

    private static XElement CAC(this InvoiceLine line, string name, bool isCreditNote)
    {
        return XElement.CAC(name, 
                            line.Identifier.CBC("ID"),
                            line.Note?.CBC("Note"),
                            line.Quantity.CBC(isCreditNote ? "CreditedQuantity" : "InvoicedQuantity"),
                            line.NetAmount.CBC("LineExtensionAmount"),
                            line.Period?.CAC("InvoicePeriod"),
                            line.PurchaseOrderLineReference?.CBC("LineID").SurroundWithCAC("OrderLineReference"),
                            line.InvoicedObjectIdentifier != null ? XElement.CAC("DocumentReference", 
                                                                            line.InvoicedObjectIdentifier.CBC("ID"), 
                                                                            XElement.CBC("DocumentTypeCode", 130)) : null,
                            XElement.CAC("Item",
                                line.Item.Description?.CBC("Description"),
                                line.Item.Name.CBC("Name"),
                                line.Item.BuyersIdentifier?.CBC("ID").SurroundWithCAC("BuyersItemIdentification"),
                                line.Item.SellersIdentifier?.CBC("ID").SurroundWithCAC("SellersItemIdentification"),
                                line.Item.StandardIdentifier?.CBC("ID").SurroundWithCAC("StandardItemIdentification"),
                                line.Item.CountryOfOrigin?.CBC("IdentificationCode").SurroundWithCAC("OriginCountry"),
                                line.Item.ClassificationIdentifier.Select(x => XElement.CAC("CommodityClassification", XElement.CBC("ItemClassificationCode", x.SchemeIdentifier?.ToAttribute("listID"), x.Value))),
                                XElement.CAC("ClassifiedTaxCategory",
                                    line.VATInformations.VATCategoryCode.CBC("ID"),
                                    line.VATInformations.VATRate.CBC("Percent"),
                                    XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT"))),
                                line.Item.Attributes.Select(x => XElement.CAC("AdditionalItemProperty", 
                                                                                    x.Name.CBC("Name"), 
                                                                                    x.Value.CBC("Value")))
                                ),
                            XElement.CAC("Price",
                                line.PriceDetails.ItemNetPrice.CBC("PriceAmount"),
                                line.PriceDetails.ItemPriceBaseQuantity?.CBC("BaseQuantity")
                            ));
    }

    private static XElement CAC(this DocumentTotals documentTotals, string name)
    {
        return XElement.CAC(name, 
            [
                documentTotals.SumOfInvoiceLineNetAmount.CBC("LineExtensionAmount"),
                documentTotals.SumOfAllowancesOnDocumentLevel?.CBC("AllowanceTotalAmount"),
                documentTotals.SumOfChargesOnDocumentLevel?.CBC("ChargeTotalAmount"),
                documentTotals.InvoiceTotalAmountWithoutVAT.CBC("TaxExclusiveAmount"),
                documentTotals.InvoiceTotalVATAmount?.CBC("TaxTotal"),
                documentTotals.InvoiceTotalAmountWithVAT.CBC("TaxInclusiveAmount"),
                documentTotals.PaidAmount?.CBC("PrepaidAmount"),
                documentTotals.AmountDueForPayment.CBC("PayableAmount")
            ]);
    }

    private static XElement CAC(this InvoiceNote invoiceNote, string name)
    {
        if (invoiceNote.SubjectCode != null)
        {
            return XElement.CBC(name, $"#{invoiceNote.SubjectCode.Value}#{invoiceNote.Note.Value}");
        }
        else
        {
            return invoiceNote.Note.CBC(name);
        }
    }

    private static XElement CAC(this InvoicePeriod period, string name, VATPointDateCode? vatPointDateCode)
    {
        return XElement.CAC(name,
                                period.StartDate?.CBC("StartDate"),
                                period.EndDate?.CBC("EndDate"),
                                vatPointDateCode?.CBC("DescriptionCode")
                                );
    }

    private static XElement CAC(this PrecedingInvoiceReference reference, string name)
    {
        return XElement.CAC(name,
                            XElement.CAC("InvoiceDocumentReference",
                                reference.InvoiceReference.CBC("ID"),
                                reference.InvoiceIssueDate?.CBC("IssueDate")));
    }

    private static XElement CAC(this IEnumerable<VATBreakdown> vatBreakdowns, string name)
    {
        return XElement.CAC(name,
                            Amount.EUR(vatBreakdowns.Sum(vatBreakdown => vatBreakdown.TaxAmount.Value)).CBC("TaxAmount"),
                            vatBreakdowns.Select(vatBreakdown => 
                                XElement.CAC("TaxSubtotal",
                                    vatBreakdown.TaxableAmount.CBC("TaxableAmount"),
                                    vatBreakdown.TaxAmount.CBC("TaxAmount"),           
                                    XElement.CAC("TaxCategory",
                                        vatBreakdown.VATCategoryCode.CBC("ID"),
                                        vatBreakdown.VATCategoryRate.CBC("Percent"),
                                        XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT"))
                                    )
                                )
                            )
        );
    }

    private static XElement CAC(this IAllowanceCharge allowanceCharge, string name)
    {
        bool chargeIndicator = allowanceCharge is DocumentLevelCharges;

        return XElement.CAC(name,
                            XElement.CBC("ChargeIndicator", chargeIndicator),
                            allowanceCharge.ReasonCode?.CBC("AllowanceChargeReasonCode"),
                            allowanceCharge.Reason?.CBC("AllowanceChargeReason"),
                            allowanceCharge.Percentage?.CBC("MultiplierFactorNumeric"),
                            allowanceCharge.Amount.CBC("Amount"),
                            allowanceCharge.BaseAmount?.CBC("BaseAmount"),
                            XElement.CAC("TaxCategory",
                                    allowanceCharge.VATCategoryCode.CBC("ID"),
                                    allowanceCharge.VATRate.CBC("Percent"),
                                    XElement.CAC("TaxScheme", XElement.CBC("ID", "VAT"))
                                    )
                            );
    }
}
