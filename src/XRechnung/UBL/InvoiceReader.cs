using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace XRechnung.UBL;

public static class InvoiceReader
{
    public static Invoice ToInvoice(this XDocument document, bool skipValidation = false)
    {
        XElement? root = document.Root ?? throw new FormatException("The UBL document has no root element.");

        bool isCreditNote = root.Name == UblNamespaces.CreditNote + "CreditNote";
        if (isCreditNote == false && root.Name != UblNamespaces.Invoice + "Invoice")
        {
            throw new FormatException("The UBL document root must be an Invoice or CreditNote element in the corresponding UBL namespace.");
        }

        XElement? supplierParty = root.CAC("AccountingSupplierParty")?.CAC("Party");

        Invoice invoice = new Invoice()
        {
            ProcessControl = root.ProcessControl(),
            InvoiceNumber = root.CBC("ID")?.Identifier()!,
            IssueDate = root.CBC("IssueDate")?.Date()!,
            VATPointDate = root.CBC("TaxPointDate")?.Date(),
            VATPointDateCode = root.CAC("InvoicePeriod")?.CBC("DescriptionCode")?.VATPointDateCode(),
            PaymentDueDate = root.CBC("DueDate")?.Date(),
            InvoiceTypeCode = root.CBC(isCreditNote ? "CreditNoteTypeCode" : "InvoiceTypeCode")?.InvoiceTypeCode()!,
            CurrencyCode = root.CBC("DocumentCurrencyCode")?.CurrencyCode()!,
            BuyerReference = root.CBC("BuyerReference")?.Text()!,
            PrecedingInvoiceReference = root.CACs("BillingReference").Select(x => x.PrecedingInvoiceReference()).ToArray(),
            Seller = root.CAC("AccountingSupplierParty")?.Seller()!,
            Buyer = root.CAC("AccountingCustomerParty")?.Buyer()!,
            Payee = root.CAC("PayeeParty")?.Payee(),
            SellerTaxRepresentativeParty = root.CAC("TaxRepresentativeParty")?.SellerTaxRepresentativeParty(),
            PaymentInstructions = root.CAC("PaymentMeans")?.PaymentInstructions(supplierParty?.CAC("PartyIdentification")?.CBC("ID"))!,
            DocumentTotals = root.CAC("LegalMonetaryTotal")?.DocumentTotals()!,
            VATBreakdowns = root.CAC("TaxTotal")?.VatBreakdowns()!,
            InvoiceLines = root.CACs(isCreditNote ? "CreditNoteLine" : "InvoiceLine").Select(x => x.InvoiceLine(isCreditNote)).ToArray(),
            InvoiceNotes = root.CACs("Note").Select(x => x.InvoiceNote()).ToArray(),
            DocumentLevelAllowances = root.CACs("AllowanceCharge")
                                            .Where(x => !ChargeIndicator(x))
                                            .Select(x => x.Allowance())
                                            .ToArray(),
            DocumentLevelCharges = root.CACs("AllowanceCharge")
                                            .Where(ChargeIndicator)
                                            .Select(x => x.Charge())
                                            .ToArray(),
            ContractReference = root.CAC("ContractDocumentReference")?.CBC("ID")?.DocumentReference(),
            ReceivingAdviceReference = root.CAC("ReceivingAdviceReference")?.CBC("ID")?.DocumentReference(),
            DespatchAdviceReference = root.CAC("DespatchAdviceReference")?.CBC("ID")?.DocumentReference(),
            InvoicedObjectIdentifier = root.CAC("AdditionalDocumentReference")?.CBC("ID")?.Identifier(),
            ProjectReference = root.CAC("ProjectReference")?.CBC("ID")?.DocumentReference(),
            BuyerAccountingReference = root.CAC("AccountingCost")?.Text(),
            PurchaseOrderReference = root.CAC("OrderReference")?.PurchaseOrderReference(),
            SalesOrderReference = root.CAC("OrderReference")?.SalesOrderReference(),
            PaymentTerms = root.CAC("PaymentTerms")?.CBC("Note")?.Text(),
            DeliveryInformation = root.Delivery()
        };

        if (skipValidation == false)
        {
            invoice.Validate();
        }

        return invoice;
    }

    private sealed record AllowanceChargeData(
        Amount Amount,
        Amount? BaseAmount,
        Percentage? Percentage,
        VATCategoryCode VATCategoryCode,
        Percentage VATRate,
        Text? Reason,
        Code? ReasonCode);

    /// <summary>
    /// Gets a common basic component.
    /// </summary>
    private static XElement? CBC(this XElement element, string name) => element.Element(UblNamespaces.CommonBasicComponents + name);

    /// <summary>
    /// Gets a common aggregate component.
    /// </summary>
    private static XElement? CAC(this XElement element, string name) => element.Element(UblNamespaces.CommonAggregateComponents + name);

    /// <summary>
    /// Gets common aggregate components.
    /// </summary>
    private static IEnumerable<XElement> CACs(this XElement element, string name) => element.Elements(UblNamespaces.CommonAggregateComponents + name);

    private static string OptionalAttribute(XElement element, XName name)
    {
        return (string?)element.Attribute(name) ?? string.Empty;
    }

    private static decimal Decimal(string value)
    {
        if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result))
        {
            return result;
        }

        return 0;
    }

    private static Date? Date(this XElement element)
    {
        if (DateOnly.TryParseExact(element.Value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
        {
            return date;
        }

        return null;
    }

    private static InvoiceTypeCode InvoiceTypeCode(this XElement element)
    {
        return new InvoiceTypeCode() { Value = element.Value };
    }

    private static VATPointDateCode VATPointDateCode(this XElement element)
    {
        return new VATPointDateCode { Value = element.Value };
    }

    private static CurrencyCode CurrencyCode(this XElement element)
    {
        return new CurrencyCode { Value = element.Value };
    }

    private static Text Text(this XElement element)
    {
        return new Text { Value = element.Value };
    }

    private static Identifier Identifier(this XElement element)
    {
        return new Identifier
        {
            Value = element.Value,
            SchemeIdentifier = (string?)element.Attribute("schemeID")
        };
    }
    
    private static ElectronicAddress ElectronicAddress(this XElement element)
    {
        return new ElectronicAddress
        {
            Value = element.Value,
            SchemeIdentifier = (string?)element.Attribute("schemeID")
        };
    }

    private static Amount Amount(this XElement element)
    {
        return new Amount
        {
            Value = Decimal(element.Value),
            CurrencyCode = new CurrencyCode { Value = ((string?)element.Attribute("currencyID"))! }
        };
    }

    private static Percentage Percentage(this XElement element)
    {
        return new Percentage { Value = Decimal(element.Value) };
    }

    private static VATCategoryCode TaxCategoryCode(this XElement element)
    {
        return new VATCategoryCode { Value = element.Value };
    }

    private static Code Code(this XElement element)
    {
        return new Code { Value = element.Value };
    }

    private static InvoicePeriod InvoicePeriod(this XElement element)
    {
        return new InvoicePeriod
        {
            StartDate = element.CBC("StartDate")?.Date(),
            EndDate = element.CBC("EndDate")?.Date()
        };
    }
    
    private static InvoiceLinePeriod InvoiceLinePeriod(this XElement element)
    {
        return new InvoiceLinePeriod
        {
            StartDate = element.CBC("StartDate")?.Date(),
            EndDate = element.CBC("EndDate")?.Date()
        };
    }

    private static SellerPostalAddress SellerPostalAddress(this XElement element)
    {
        XElement? country = element.CAC("Country");
        return new SellerPostalAddress
        {
            AddressLine1 = element.CBC("StreetName")?.Text(),
            AddressLine2 = element.CBC("AdditionalStreetName")?.Text(),
            City = element.CBC("CityName")?.Text()!,
            PostCode = element.CBC("PostalZone")?.Text()!,
            CountryCode = country?.CBC("IdentificationCode")?.CountryCode()!
        };
    }

    private static BuyerPostalAddress BuyerPostalAddress(this XElement element)
    {
        XElement? country = element.CAC("Country");
        return new BuyerPostalAddress
        {
            AddressLine1 = element.CBC("StreetName")?.Text(),
            AddressLine2 = element.CBC("AdditionalStreetName")?.Text(),
            City = element.CBC("CityName")?.Text()!,
            PostCode = element.CBC("PostalZone")?.Text()!,
            CountryCode = country?.CBC("IdentificationCode")?.CountryCode()!
        };
    }

    private static CountryCode CountryCode(this XElement element)
    {
        return new CountryCode { Value = element.Value };
    }

    private static PaymentMeansCode PaymentCode(this XElement element)
    {
        return new PaymentMeansCode { Value = element.Value };
    }

    private static DeliveryAddress DeliveryAddress(this XElement element)
    {
        return new DeliveryAddress
        {
            AddressLine1 = element.CBC("StreetName")?.Text(),
            AddressLine2 = element.CBC("AdditionalStreetName")?.Text(),
            AddressLine3 = element.CAC("AddressLine")?.CBC("Line")?.Text(),
            City = element.CBC("CityName")?.Text()!,
            PostCode = element.CBC("PostalZone")?.Text()!,
            CountryCode = element.CAC("Country")?.CBC("IdentificationCode")?.CountryCode()!
        };
    }

    private static SellerContact SellerContact(this XElement element)
    {
        return new SellerContact
        {
            Name = element.CBC("Name")?.Text()!,
            TelephoneNumber = element.CBC("Telephone")?.Text()!,
            EmailAddress = element.CBC("ElectronicMail")?.Text()!
        };
    }

    private static Seller Seller(this XElement supplierParty)
    {
        XElement? party = supplierParty.CAC("Party");
        IEnumerable<XElement> taxSchemes = party?.CACs("PartyTaxScheme").ToArray() ?? [];
        XElement? vatScheme = taxSchemes.FirstOrDefault(x => (string?)x.CAC("TaxScheme")?.CBC("ID") == "VAT");
        XElement? registrationScheme = taxSchemes.FirstOrDefault(x => (string?)x.CAC("TaxScheme")?.CBC("ID") == "FC");
        XElement? legalEntity = party?.CAC("PartyLegalEntity");

        return new Seller
        {
            Name = legalEntity?.CBC("RegistrationName")?.Text()!,
            TradingName = party?.CAC("PartyName")?.CBC("Name")?.Text(),
            LegalRegistrationIdentifier = legalEntity?.CBC("CompanyID")?.Identifier(),
            VATIdentifier = vatScheme?.CBC("CompanyID")?.Identifier(),
            TaxRegistrationIdentifier = registrationScheme?.CBC("CompanyID")?.Identifier(),
            AdditionalLegalInformation = legalEntity?.CBC("CompanyLegalForm")?.Text(),
            ElectronicAddress = party?.CBC("EndpointID")?.ElectronicAddress()!,
            PostalAddress = party?.CAC("PostalAddress")?.SellerPostalAddress()!,
            Contact = party?.CAC("Contact")?.SellerContact()!
        };
    }

    private static Buyer Buyer(this XElement customerParty)
    {
        XElement? party = customerParty.CAC("Party");
        XElement? taxScheme = party?.CACs("PartyTaxScheme").FirstOrDefault(x => (string?)x.CAC("TaxScheme")?.CBC("ID") == "VAT");
        XElement? legalEntity = party?.CAC("PartyLegalEntity");
        XElement? contact = party?.CAC("Contact");

        return new Buyer
        {
            Name = legalEntity?.CBC("RegistrationName")?.Text()!,
            TradingName = party?.CAC("PartyName")?.CBC("Name")?.Text(),
            Identifier = party?.CAC("PartyIdentification")?.CBC("ID")?.Text(),
            LegalRegistrationIdentifier = legalEntity?.CBC("CompanyID")?.Identifier(),
            VATIdentifier = taxScheme?.CBC("CompanyID")?.Identifier(),
            ElectronicAddress = party?.CBC("EndpointID")?.ElectronicAddress()!,
            PostalAddress = party?.CAC("PostalAddress")?.BuyerPostalAddress()!,
            Contact = contact?.BuyerContact()
        };
    }

    private static BuyerContact BuyerContact(this XElement element)
    {
        return new BuyerContact
        {
            Name = element.CBC("Name")?.Text(),
            TelephoneNumber = element.CBC("Telephone")?.Text(),
            EmailAddress = element.CBC("ElectronicMail")?.Text()
        };
    }

    private static Payee Payee(this XElement element)
    {
        return new Payee
        {
            Name = element.CAC("PartyName")?.CBC("Name")?.Text()!,
            Identifier = element.CAC("PartyIdentification")?.CBC("ID")?.Identifier(),
            LegalRegistrationIdentifier = element.CAC("PartyLegalEntity")?.CBC("CompanyID")?.Identifier()
        };
    }

    private static SellerTaxRepresentativeParty SellerTaxRepresentativeParty(this XElement element)
    {
        XElement? taxScheme = element.CACs("PartyTaxScheme").FirstOrDefault(x => (string?)x.CAC("TaxScheme")?.CBC("ID") == "VAT");
        XElement? address = element.CAC("PostalAddress");

        return new SellerTaxRepresentativeParty
        {
            Name = element.CAC("PartyName")?.CBC("Name")?.Text()!,
            VATIdentifier = taxScheme?.CBC("CompanyID")?.Identifier()!,
            PostalAddress = new SellerTaxRepresentativePostalAddress
            {
                AddressLine1 = address?.CBC("StreetName")?.Text(),
                AddressLine2 = address?.CBC("AdditionalStreetName")?.Text(),
                AddressLine3 = address?.CAC("AddressLine")?.CBC("Line")?.Text(),
                City = address?.CBC("CityName")?.Text(),
                PostalCode = address?.CBC("PostalZone")?.Text(),
                CountryCode = address?.CAC("Country")?.CBC("IdentificationCode")?.CountryCode()!
            }
        };
    }

    private static DeliveryInformation? Delivery(this XElement root)
    {
        XElement? element = root.CAC("Delivery");
        XElement? invoicePeriod = root.CAC("InvoicePeriod");

        if (element == null)
        {
            return invoicePeriod == null ? null : new DeliveryInformation { Period = InvoicePeriod(invoicePeriod) };
        }

        XElement? location = element.CAC("DeliveryLocation");
        XElement? address = location?.CAC("Address");
        XElement? partyName = element.CAC("DeliveryParty")?.CAC("PartyName");

        return new DeliveryInformation
        {
            ActualDeliveryDate = element.CBC("ActualDeliveryDate")?.Date(),
            DeliverToLocationIdentifier = location?.CBC("ID")?.Identifier(),
            DeliverToPartyName = partyName?.CBC("Name")?.Text(),
            Period = invoicePeriod == null ? null : InvoicePeriod(invoicePeriod),
            DeliverToAddress = address?.DeliveryAddress()
        };
    }

    private static PaymentInstructions PaymentInstructions(this XElement paymentMeans, XElement? creditorIdentifier)
    {
        XElement? code = paymentMeans.CBC("PaymentMeansCode");
        XElement? paymentMandate = paymentMeans.CAC("PaymentMandate");

        return new PaymentInstructions
        {
            PaymentMeansTypeCode = code?.PaymentCode()!,
            PaymentMeansText = (string?)code?.Attribute("name") is { } name ? new Text { Value = name } : null,
            RemittanceInformation = paymentMeans.CBC("PaymentID")?.Text(),
            CreditTransfer = paymentMeans.CACs("PayeeFinancialAccount").Select(x => x.CreditTransfer()).ToArray(),
            PaymentCardInformation = paymentMeans.CAC("CardAccount")?.PaymentCardInformation(),
            DirectDebit = paymentMandate == null ? null : new DirectDebit
            {
                MandateReferenceIdentifier = paymentMandate.CBC("ID")?.Identifier()!,
                BankAssignedCreditorIdentifier = creditorIdentifier?.Identifier()!,
                DebitedAccountIdentifier = paymentMandate.CAC("PayerFinancialAccount")?.CBC("ID")?.Identifier()!
            }
        };
    }

    private static CreditTransfer CreditTransfer(this XElement account)
    {
        return new CreditTransfer
        {
            AccountIdentifier = account.CBC("ID")?.Identifier()!,
            AccountName = account.CBC("Name")?.Text(),
            ServiceProviderIdentifier = account.CAC("FinancialInstitutionBranch")?.CBC("ID")?.Identifier()
        };
    }

    private static PaymentCardInformation PaymentCardInformation(this XElement element)
    {
        return new PaymentCardInformation()
        {
            PrimaryAccountNumber = element.CBC("PrimaryAccountNumberID")?.Text()!,
            HolderName = element.CBC("HolderName")?.Text()
        };
    }

    private static InvoiceNote InvoiceNote(this XElement element)
    {
        string value = element.Value;

        if (value.StartsWith('#'))
        {
            var separator = value.IndexOf('#', 1);
            if (separator > 1)
            {
                return new InvoiceNote
                {
                    SubjectCode = new InvoiceNoteCode { Value = value[1..separator] },
                    Note = new Text { Value = value[(separator + 1)..] }
                };
            }
        }

        return new InvoiceNote { Note = new Text { Value = value } };
    }

    private static VATBreakdown[] VatBreakdowns(this XElement? taxTotal)
    {
        return taxTotal?.CACs("TaxSubtotal")
                        .Select(subtotal => subtotal.VatBreakdown())
                        .ToArray() ?? [];
    }

    private static VATBreakdown VatBreakdown(this XElement subtotal)
    {
        XElement? category = subtotal.CAC("TaxCategory");

        return new VATBreakdown
        {
            TaxableAmount = subtotal.CBC("TaxableAmount")?.Amount()!,
            TaxAmount = subtotal.CBC("TaxAmount")?.Amount()!,
            VATCategoryCode = category?.CBC("ID")?.TaxCategoryCode()!,
            VATCategoryRate = category?.CBC("Percent")?.Percentage()!
        };
    }

    private static DocumentTotals DocumentTotals(this XElement totals)
    {
        return new DocumentTotals
        {
            SumOfInvoiceLineNetAmount = totals.CBC("LineExtensionAmount")?.Amount()!,
            SumOfAllowancesOnDocumentLevel = totals.CBC("AllowanceTotalAmount")?.Amount(),
            SumOfChargesOnDocumentLevel = totals.CBC("ChargeTotalAmount")?.Amount(),
            InvoiceTotalAmountWithoutVAT = totals.CBC("TaxExclusiveAmount")?.Amount()!,
            InvoiceTotalVATAmount = totals.CBC("TaxTotal")?.Amount(),
            InvoiceTotalAmountWithVAT = totals.CBC("TaxInclusiveAmount")?.Amount()!,
            PaidAmount = totals.CBC("PrepaidAmount")?.Amount(),
            AmountDueForPayment = totals.CBC("PayableAmount")?.Amount()!
        };
    }

    private static bool ChargeIndicator(XElement element)
    {
        string? value = element.CBC("ChargeIndicator")?.Value;

        return !string.IsNullOrWhiteSpace(value) && XmlConvert.ToBoolean(value);
    }

    private static DocumentLevelAllowances Allowance(this XElement element)
    {
        AllowanceChargeData data = AllowanceCharge(element, false);

        return new DocumentLevelAllowances
        {
            Amount = data.Amount,
            BaseAmount = data.BaseAmount,
            Percentage = data.Percentage,
            VATCategoryCode = data.VATCategoryCode,
            VATRate = data.VATRate,
            Reason = data.Reason,
            ReasonCode = data.ReasonCode
        };
    }

    private static DocumentLevelCharges Charge(this XElement element)
    {
        AllowanceChargeData data = AllowanceCharge(element, true);

        return new DocumentLevelCharges
        {
            Amount = data.Amount,
            BaseAmount = data.BaseAmount,
            Percentage = data.Percentage,
            VATCategoryCode = data.VATCategoryCode,
            VATRate = data.VATRate,
            Reason = data.Reason,
            ReasonCode = data.ReasonCode
        };
    }

    private static AllowanceChargeData AllowanceCharge(this XElement element, bool expectedCharge)
    {
        bool isCharge = ChargeIndicator(element);

        if (isCharge != expectedCharge)
        {
            throw new FormatException("The UBL AllowanceCharge has an inconsistent ChargeIndicator.");
        }

        XElement? category = element.CAC("TaxCategory");

        return new AllowanceChargeData(
            element.CBC("Amount")?.Amount()!,
            element.CBC("BaseAmount")?.Amount(),
            element.CBC("MultiplierFactorNumeric")?.Percentage(),
            category?.CBC("ID")?.TaxCategoryCode()!,
            category?.CBC("Percent")?.Percentage()!,
            element.CBC("AllowanceChargeReason")?.Text(),
            element.CBC("AllowanceChargeReasonCode")?.Code());
    }

    private static InvoiceLine InvoiceLine(this XElement element, bool isCreditNote)
    {
        XElement? item = element.CAC("Item");
        XElement? taxCategory = item?.CAC("ClassifiedTaxCategory");
        XElement? price = element.CAC("Price");

        return new InvoiceLine
        {
            Identifier = element.CBC("ID")?.Identifier()!,
            Note = element.CBC("Note")?.Text(),
            InvoicedObjectIdentifier = element.CAC("DocumentReference")?.CBC("ID")?.Identifier(),
            Quantity = element.CBC(isCreditNote ? "CreditedQuantity" : "InvoicedQuantity")?.Quantity()!,
            NetAmount = element.CBC("LineExtensionAmount")?.Amount()!,
            Period = element.CAC("InvoicePeriod")?.InvoiceLinePeriod()!,
            PurchaseOrderLineReference = element.CAC("OrderLineReference")?.CBC("LineID")?.DocumentReference()!,
            PriceDetails = new PriceDetails
            {
                ItemNetPrice = price?.CBC("PriceAmount")?.UnitPriceAmount()!,
                ItemPriceBaseQuantity = price?.CBC("BaseQuantity")?.Quantity()
            },
            VATInformations = new VATInformation
            {
                VATCategoryCode = taxCategory?.CBC("ID")?.TaxCategoryCode()!,
                VATRate = taxCategory?.CBC("Percent")?.Percentage()!
            },
            Item = item?.ItemInformation()!
        };
    }

    private static Quantity Quantity(this XElement element)
    {
        return new Quantity
        {
            Value = Decimal(element.Value),
            UnitCode = new QuantityCode { Value = OptionalAttribute(element, "unitCode") }
        };
    }

    private static ItemInformation ItemInformation(this XElement item)
    {
        return new ItemInformation
        {
            Name = item.CBC("Name")?.Text()!,
            Description = item.CBC("Description")?.Text(),
            SellersIdentifier = item.CAC("SellersItemIdentification")?.CBC("ID")?.Identifier(),
            BuyersIdentifier = item.CAC("BuyersItemIdentification")?.CBC("ID")?.Identifier(),
            StandardIdentifier = item.CAC("StandardItemIdentification")?.CBC("ID")?.Identifier(),
            CountryOfOrigin = item.CAC("OriginCountry")?.CBC("IdentificationCode")?.CountryCode(),
            ClassificationIdentifier = item.CACs("CommodityClassification")
                                           .Select(x => x.CBC("ItemClassificationCode")?.ItemClassification()!)
                                           .ToArray(),
            Attributes = item.CACs("AdditionalItemProperty")
                                .Select(attribute => attribute.ItemAttribute())
                                .ToArray()
        };
    }

    private static ItemAttribute ItemAttribute(this XElement element)
    {
        return new ItemAttribute
        {
            Name = element.CBC("Name")?.Text()!,
            Value = element.CBC("Value")?.Text()!
        };
    }

    private static UnitPriceAmount UnitPriceAmount(this XElement element)
    {
        return new UnitPriceAmount
        {
            Value = Decimal(element.Value),
            CurrencyCode = new CurrencyCode { Value = OptionalAttribute(element, "currencyID") }
        };
    }

    private static ItemClassification ItemClassification(this XElement element)
    {
        return new ItemClassification
        {
            Value = element.Value,
            SchemeIdentifier = (string?)element.Attribute("listID")
        };
    }

    private static DocumentReference DocumentReference(this XElement element)
    {
        return new DocumentReference
        {
            Value = element.Value!
        };
    }

    private static DocumentReference? PurchaseOrderReference(this XElement? orderReference)
    {
        string? value = orderReference?.CBC("ID")?.Value;
        return string.IsNullOrEmpty(value) || value == "NA" ? null : new DocumentReference { Value = value };
    }

    private static DocumentReference? SalesOrderReference(this XElement? orderReference)
    {
        string? value = orderReference?.CBC("SalesOrderID")?.Value;
        return value == null ? null : new DocumentReference { Value = value };
    }

    private static ProcessControl ProcessControl(this XElement root)
    {
        return new ProcessControl
        {
            SpecificationIdentifier = root.CBC("CustomizationID")?.Identifier()!,
            BusinessProcessType = root.CBC("ProfileID")?.Text()!
        };
    }

    private static PrecedingInvoiceReference PrecedingInvoiceReference(this XElement element)
    {
        XElement? reference = element.CAC("InvoiceDocumentReference");

        return new PrecedingInvoiceReference()
        {
            InvoiceReference = reference?.CBC("ID")?.DocumentReference()!,
            InvoiceIssueDate = reference?.CBC("IssueDate")?.Date()
        };
    }
}
