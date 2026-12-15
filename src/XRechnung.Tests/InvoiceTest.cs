using System.Text;
using System.Xml.Linq;
using XRechnung.UBL;
using Xunit;

namespace XRechnung.Tests;

public class InvoiceTest
{
    [Fact]
    public void Create()
    {
        Invoice invoice = CreateInvoice();

        Assert.Equal(250, invoice.DocumentTotals.SumOfInvoiceLineNetAmount.Value);
        Assert.Equal(30, invoice.DocumentTotals.SumOfAllowancesOnDocumentLevel!.Value);
        Assert.Equal(60, invoice.DocumentTotals.SumOfChargesOnDocumentLevel!.Value);
        Assert.Equal(280, invoice.DocumentTotals.InvoiceTotalAmountWithoutVAT.Value);
        Assert.Equal(333.2m, invoice.DocumentTotals.InvoiceTotalAmountWithVAT.Value);
        Assert.Equal(10, invoice.DocumentTotals.PaidAmount!.Value);
        Assert.Equal(323.2m, invoice.DocumentTotals.AmountDueForPayment.Value);
    }

    [Fact]
    public async Task Write()
    {
        Invoice invoice = CreateInvoice();

        XDocument document = invoice.ToUblDocument();

        MemoryStream mem = new MemoryStream();
        await document.SaveAsync(mem, SaveOptions.None, TestContext.Current.CancellationToken);

        byte[] data = mem.ToArray();

        string xml = Encoding.UTF8.GetString(data);
    }

    [Fact]
    public void ReadAndWrite()
    {
        Invoice invoice = CreateInvoice();

        XDocument document = invoice.ToUblDocument();

        Invoice invoice2 = document.ToInvoice();

        Assert.Equivalent(invoice, invoice2);
    }

    [Fact]
    public void ReadAndWritePreservesAdditionalFields()
    {
        Invoice invoice = CreateInvoice();
        invoice.VATPointDateCode = VATPointDateCode.DeliveryDate;
        invoice.DeliveryInformation = new DeliveryInformation
        {
            Period = new InvoicePeriod
            {
                StartDate = new DateOnly(2026, 01, 01),
                EndDate = new DateOnly(2026, 01, 31)
            }
        };
        invoice.Seller.AdditionalLegalInformation = "Amtsgericht Berlin";
        invoice.Buyer.Identifier = "K-123";
        invoice.Payee = new Payee
        {
            Name = "Zahlungsempfänger GmbH",
            Identifier = new Identifier { Value = "PAYEE-123", SchemeIdentifier = "0099" },
            LegalRegistrationIdentifier = new Identifier { Value = "HRB-123", SchemeIdentifier = "0002" }
        };
        invoice.SellerTaxRepresentativeParty = new SellerTaxRepresentativeParty
        {
            Name = "Steuervertretung GmbH",
            VATIdentifier = new Identifier { Value = "DE123456789", SchemeIdentifier = "VA" },
            PostalAddress = new SellerTaxRepresentativePostalAddress
            {
                AddressLine1 = "Vertreterstraße 1",
                AddressLine2 = "Gebäude A",
                AddressLine3 = "Postfach 10",
                City = "Berlin",
                PostalCode = "10115",
                CountryCode = CountryCode.Deutschland
            }
        };
        invoice.PaymentInstructions.DirectDebit = new DirectDebit
        {
            MandateReferenceIdentifier = new Identifier { Value = "MANDATE-123", SchemeIdentifier = "MD" },
            BankAssignedCreditorIdentifier = new Identifier { Value = "DE98ZZZ09999999999", SchemeIdentifier = "SEPA" },
            DebitedAccountIdentifier = new Identifier { Value = "DE89370400440532013000", SchemeIdentifier = "IBAN" }
        };
        invoice.InvoiceLines[0].Item.ClassificationIdentifier =
        [
            new ItemClassification { Value = "12345678", SchemeIdentifier = "TST" }
        ];

        XDocument document = invoice.ToUblDocument(skipValidation: true);

        Invoice invoice2 = document.ToInvoice(skipValidation: true);

        Assert.Equivalent(invoice, invoice2);
    }

    [Fact]
    public void ReadAndWriteCreditNote()
    {
        Invoice invoice = CreateInvoice();
        invoice.InvoiceTypeCode = InvoiceTypeCode.CreditNote;
        invoice.PaymentDueDate = null;
        invoice.VATPointDate = new DateOnly(2026, 02, 01);

        XDocument document = invoice.ToUblDocument(skipValidation: true);

        Invoice invoice2 = document.ToInvoice(skipValidation: true);

        Assert.Equivalent(invoice, invoice2);
    }

    private Invoice CreateInvoice()
    {
        Invoice invoice = Invoice.Create(
            "123456",
            new DateOnly(2026, 01, 30),
            InvoiceTypeCode.CommercialInvoice,
            CurrencyCode.EUR,
            "Leitweg-ID 123",
            new Seller()
            {
                Name = "Musterfirma GmbH",
                TradingName = "Musterfirma",
                ElectronicAddress = ElectronicAddress.ElectronicMail("info@musterfirma.de"),
                VATIdentifier = "DE123456789",
                Contact = new SellerContact()
                {
                    EmailAddress = "info@musterfirma.de",
                    Name = "Mustermann",
                    TelephoneNumber = "030 / 1234567890"
                },
                PostalAddress = new SellerPostalAddress() { AddressLine1 = "Musterstraße 1", PostCode = "12345", City = "Musterstadt", CountryCode = CountryCode.Deutschland }
            },
            new Buyer()
            {
                Name = "Kundenfirma GmbH",
                TradingName = "Kundenfirma",
                ElectronicAddress = ElectronicAddress.ElectronicMail("info@kundenfirma.de"),
                VATIdentifier = "DE987654321",
                Contact = new BuyerContact()
                {
                    EmailAddress = "info@kundenfirma.de",
                    Name = "Kundenkontakt",
                    TelephoneNumber = "030 / 9876543210"
                },
                PostalAddress = new BuyerPostalAddress() { AddressLine1 = "Kundenstraße 1", PostCode = "12345", City = "Musterstadt", CountryCode = CountryCode.Deutschland }
            },
            new PaymentInstructions()
            {
                PaymentMeansTypeCode = PaymentMeansCode.SEPA_CreditTransfer,
                PaymentMeansText = "Überweisung",
                RemittanceInformation = "Rechnung RE-123456",
                CreditTransfer = [
                    new CreditTransfer()
                    {
                        AccountIdentifier = "DE89370400440532013000",
                        AccountName = "Musterfirma GmbH",
                        ServiceProviderIdentifier = "DEUTDEFFXXX"
                    }]
            },
            [
                InvoiceLine.Create("1", "Rechnungsposition 1", Quantity.Piece(2), UnitPriceAmount.EUR(50), 19)
                            .With(line =>
                            {
                                line.InvoicedObjectIdentifier = "Objekt 1";
                                line.Item.Description = "Beschreibung von Produkt A";
                                line.Item.Attributes = [ new ItemAttribute() { Name = "Color", Value = "Black" } ];
                            }),
                InvoiceLine.Create("2", "Rechnungsposition 2", Quantity.Piece(1), UnitPriceAmount.EUR(150), 19)
                            .With(line =>
                            {
                                line.InvoicedObjectIdentifier = "Objekt 2";
                                line.Item.Description = "Beschreibung von Produkt B";
                                line.Item.Attributes = [ new ItemAttribute() { Name = "Color", Value = "Red" } ];
                            }),
            ],
            Amount.EUR(10),
            [
                new DocumentLevelAllowances() { Amount = Amount.EUR(20), VATCategoryCode = VATCategoryCode.StandardRate, VATRate = 19, Reason = "Rabatt 1" },
                new DocumentLevelAllowances() { Amount = Amount.EUR(10), VATCategoryCode = VATCategoryCode.StandardRate, VATRate = 19, Reason = "Rabatt 2" }
            ],
            [
                new DocumentLevelCharges() { Amount = Amount.EUR(20), VATCategoryCode = VATCategoryCode.StandardRate, VATRate = 19, Reason = "Zuschlag 1" },
                new DocumentLevelCharges() { Amount = Amount.EUR(40), VATCategoryCode = VATCategoryCode.StandardRate, VATRate = 19, Reason = "Zuschlag 2" }
            ]);

        invoice.PaymentDueDate = new DateOnly(2026, 02, 01);
        invoice.PrecedingInvoiceReference = [ new PrecedingInvoiceReference() { InvoiceReference = "123", InvoiceIssueDate = new DateOnly(2026, 01, 01) } ];

        return invoice;
    }

    private Invoice CreateMinimalInvoice()
    {
        Invoice invoice = Invoice.Create(
            "123456",
            new DateOnly(2026, 01, 30),
            InvoiceTypeCode.CommercialInvoice,
            CurrencyCode.EUR,
            "Leitweg-ID 123",
            new Seller()
            {
                Name = "Musterfirma GmbH",
                ElectronicAddress = ElectronicAddress.ElectronicMail("info@musterfirma.de"),
                Contact = new SellerContact()
                {
                    EmailAddress = "info@musterfirma.de",
                    Name = "Mustermann",
                    TelephoneNumber = "030 / 1234567890"
                },
                PostalAddress = new SellerPostalAddress() { PostCode = "12345", City = "Musterstadt", CountryCode = CountryCode.Deutschland }
            },
            new Buyer()
            {
                Name = "Kundenfirma GmbH",
                ElectronicAddress = ElectronicAddress.ElectronicMail("info@kundenfirma.de"),
                PostalAddress = new BuyerPostalAddress() { PostCode = "12345", City = "Musterstadt", CountryCode = CountryCode.Deutschland }
            },
            new PaymentInstructions()
            {
                PaymentMeansTypeCode = PaymentMeansCode.SEPA_CreditTransfer,
                CreditTransfer = [
                    new CreditTransfer()
                    {
                        AccountIdentifier = "DE89370400440532013000"
                    }]
            },
            [
                new InvoiceLine()
                {
                    Identifier = "1",
                    Quantity = Quantity.Piece(2),
                    NetAmount = Amount.EUR(100),
                    PriceDetails = new PriceDetails()
                    {
                        ItemNetPrice = UnitPriceAmount.EUR(50)
                    },
                    VATInformations = new VATInformation()
                    {
                        VATCategoryCode = VATCategoryCode.StandardRate,
                        VATRate = 19,
                    },
                    Item = new ItemInformation()
                    {
                        Name = "Produkt A"
                    }
                }]);

        invoice.PaymentDueDate = new DateOnly(2026, 02, 01);

        return invoice;
    }
}
