# XRechnung

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](https://opensource.org/licenses/MIT)
[![NuGet](https://img.shields.io/nuget/v/AsyncKeyLock.svg?style=flat-square)](https://www.nuget.org/packages/XRechnung)

A .NET library for creating, validating, reading, and writing electronic invoices as UBL 2.1 XML.

XRechnung is the German standard for machine-readable invoices. It is commonly used for invoicing public authorities and is based on EN 16931.

## Features

- Create typed XRechnung invoices
- Automatic calculation of VAT breakdowns and document totals
- Export invoices to UBL 2.1 XML
- Read UBL 2.1 invoices back into objects
- Built-in business-rule validation
- Typed values and constants for currencies, countries, invoice types, VAT categories, quantities, and payment means

## Requirements

- .NET 10 or later

## Installation

```shell
dotnet add package XRechnung
```

Or add the package reference directly:

```xml
<PackageReference Include="XRechnung" />
```

## Quick start

The following example creates a simple commercial invoice and writes it as XML.

```csharp
using System.Xml.Linq;
using XRechnung;
using XRechnung.UBL;

var invoice = Invoice.Create(
    invoiceNumber: "INV-2026-001",
    issueDate: new DateOnly(2026, 12, 1),
    invoiceTypeCode: InvoiceTypeCode.CommercialInvoice,
    currencyCode: CurrencyCode.EUR,
    buyerReference: "LEITWEG-123",
    seller: new Seller
    {
        Name = "Example GmbH",
        TradingName = "Example",
        ElectronicAddress = Identifier.ElectronicMail("billing@example.de"),
        VATIdentifier = "DE123456789",
        PostalAddress = new SellerPostalAddress
        {
            AddressLine1 = "Example Street 1",
            PostCode = "10115",
            City = "Berlin",
            CountryCode = CountryCode.Deutschland
        },
        Contact = new SellerContact
        {
            Name = "Anna Example",
            TelephoneNumber = "+49 30 123456",
            EmailAddress = "billing@example.de"
        }
    },
    buyer: new Buyer
    {
        Name = "Public Authority GmbH",
        ElectronicAddress = Identifier.ElectronicMail("invoice@authority.example"),
        VATIdentifier = "DE987654321",
        PostalAddress = new BuyerPostalAddress
        {
            AddressLine1 = "Authority Street 10",
            PostCode = "10115",
            City = "Berlin",
            CountryCode = CountryCode.Deutschland
        }
    },
    paymentInstructions: new PaymentInstructions
    {
        PaymentMeansTypeCode = PaymentMeansCode.SEPA_CreditTransfer,
        RemittanceInformation = "INV-2026-001",
        CreditTransfer =
        [
            new CreditTransfer
            {
                AccountIdentifier = "DE89370400440532013000",
                AccountName = "Example GmbH",
                ServiceProviderIdentifier = "DEUTDEFFXXX"
            }
        ]
    },
    lines:
    [
        new InvoiceLine
        {
            Identifier = "1",
            Quantity = Quantity.Piece(2),
            NetAmount = Amount.EUR(200),
            PriceDetails = new PriceDetails
            {
                ItemNetPrice = UnitPriceAmount.EUR(100)
            },
            VATInformations = new VATInformation
            {
                VATCategoryCode = TaxCategoryCode.StandardRate,
                VATRate = 19
            },
            Item = new ItemInformation
            {
                Name = "Software license",
                Description = "Annual software license"
            }
        }
    ]);

invoice.PaymentDueDate = new DateOnly(2026, 12, 31);

XDocument xml = invoice.ToUblDocument();
xml.Save("invoice.xml");

Console.WriteLine($"Due: {invoice.DocumentTotals.AmountDueForPayment}");
```

## Automatic totals

`Invoice.Create` calculates document totals from the invoice lines, allowances, charges, and paid amount.

```csharp
Console.WriteLine(invoice.DocumentTotals.SumOfInvoiceLineNetAmount); // 200 EUR
Console.WriteLine(invoice.DocumentTotals.InvoiceTotalAmountWithoutVAT); // 200 EUR
Console.WriteLine(invoice.DocumentTotals.InvoiceTotalAmountWithVAT); // 238 EUR
Console.WriteLine(invoice.DocumentTotals.AmountDueForPayment); // 238 EUR

foreach (var breakdown in invoice.VATBreakdowns)
{
    Console.WriteLine($"VAT {breakdown.VATCategoryRate}%: {breakdown.TaxAmount}");
}
```

Set these optional parameters on `Invoice.Create` when applicable:

```csharp
paidAmount: Amount.EUR(20),
allowances: [
    new DocumentLevelAllowances
    {
        Amount = Amount.EUR(10),
        VATCategoryCode = TaxCategoryCode.StandardRate,
        VATRate = 19,
        Reason = "Volume discount"
    }
],
charges:
[
    new DocumentLevelCharges
    {
        Amount = Amount.EUR(5),
        VATCategoryCode = TaxCategoryCode.StandardRate,
        VATRate = 19,
        Reason = "Shipping"
    }
]
```

## Validation

Writing an invoice through `ToUblDocument()` validates it first. Validation failures are reported as an exception.

```csharp
try
{
    XDocument xml = invoice.ToUblDocument();
}
catch (Exception exception)
{
    Console.WriteLine($"Invalid invoice: {exception.Message}");
}
```

You can also run validation explicitly:

```csharp
invoice.Validate();
```

Built-in validation covers the BR, BR-CO, BR-S, BR-DE, and BR-DEC rule groups implemented by the library. It does not replace an official XRechnung or EN 16931 schema/Schematron validator for your target platform.

## Reading an invoice

Load an existing UBL invoice from a file or stream:

```csharp
using XRechnung.UBL;

XDocument xml = XDocument.Load("invoice.xml");
Invoice invoice = xml.ToInvoice();

Console.WriteLine(invoice.InvoiceNumber.Value);
Console.WriteLine(invoice.Seller.Name.Value);
Console.WriteLine(invoice.DocumentTotals.AmountDueForPayment);
```

The reader expects the UBL `Invoice` root element in the UBL Invoice namespace.

## Common values

```csharp
// Invoice types
InvoiceTypeCode.CommercialInvoice;
InvoiceTypeCode.CorrectedInvoice;
InvoiceTypeCode.CreditNote;

// Currency
CurrencyCode.EUR;

// Country
CountryCode.Deutschland;

// VAT category
TaxCategoryCode.StandardRate;

// Quantity
Quantity.Piece(2);

// Payment means
PaymentMeansCode.SEPA_CreditTransfer;

// Email electronic address
Identifier.ElectronicMail("billing@example.de");

// EUR amounts
Amount.EUR(100);
UnitPriceAmount.EUR(50);
```

String and `DateOnly` values are also converted implicitly where the corresponding library types support it:

```csharp
Identifier invoiceNumber = "INV-2026-001";
Text buyerReference = "LEITWEG-123";
Date issueDate = new DateOnly(2026, 12, 1);
```

## Additional invoice data

Properties can be set after creation for references and optional document groups:

```csharp
invoice.PaymentDueDate = new DateOnly(2026, 12, 31);
invoice.ProjectReference = "PROJECT-100";
invoice.ContractReference = "CONTRACT-42";
invoice.PurchaseOrderReference = "PO-987";
invoice.SalesOrderReference = "SO-123";
invoice.BuyerAccountingReference = "ACCOUNTING-REF";
invoice.PrecedingInvoiceReference = new PrecedingInvoiceReference
{
    InvoiceReference = "INV-2025-999",
    InvoiceIssueDate = new DateOnly(2025, 11, 30)
};
```

## Contributing

Contributions, bug reports, and feature requests are welcome through the [GitHub repository](https://github.com/usercode/XRechnung).

## License

This project is licensed under the MIT License.
