namespace XRechnung;

/// <summary>
/// Represents an electronic invoice with document data, parties, line items, VAT details, totals, and payment
/// instructions.
/// </summary>
public partial class Invoice
{    
    public static Invoice Create(
                                Identifier invoiceNumber, 
                                Date issueDate, 
                                InvoiceTypeCode invoiceTypeCode,
                                CurrencyCode currencyCode,
                                Text buyerReference, 
                                Seller seller, 
                                Buyer buyer,
                                PaymentInstructions paymentInstructions,
                                InvoiceLine[] lines,
                                Amount? paidAmount = null,
                                DocumentLevelAllowances[]? allowances = null,
                                DocumentLevelCharges[]? charges = null)
    {
        VATBreakdown[] VATBreakdowns = lines
                        .GroupBy(x => new
                        {
                            x.VATInformations.VATCategoryCode,
                            x.VATInformations.VATRate
                        })
                        .Select(x => new
                        {
                            x.Key.VATCategoryCode,
                            x.Key.VATRate,
                            TaxableAmount = x.Select(x=> x.NetAmount).SumOrZero(currencyCode) 
                                            - allowances?
                                                        .Where(a => a.VATCategoryCode == x.Key.VATCategoryCode && a.VATRate == x.Key.VATRate)
                                                        .Select(x=> x.Amount)
                                                        .Sum()
                                            + charges?
                                                        .Where(a => a.VATCategoryCode == x.Key.VATCategoryCode && a.VATRate == x.Key.VATRate)
                                                        .Select(x=> x.Amount)
                                                        .Sum(),
                        })
                        .Select(x=> new VATBreakdown()
                        {
                            VATCategoryCode = x.VATCategoryCode,
                            VATCategoryRate = x.VATRate,
                            TaxableAmount = x.TaxableAmount,
                            TaxAmount = x.TaxableAmount.GetPercentagePart(x.VATRate.Value)
                        })
                        .ToArray();

        Amount? sumOfAllowances = allowances?.Select(x=> x.Amount).Sum();
        Amount? sumOfCharges = charges?.Select(x => x.Amount).Sum();

        Amount sumOfNetAmount = lines.Select(x=> x.NetAmount).SumOrZero(currencyCode);
        Amount totalAmountWithoutVAT = sumOfNetAmount - sumOfAllowances + sumOfCharges;
        Amount totalAmountWithVAT = totalAmountWithoutVAT + VATBreakdowns.Select(x => x.TaxAmount).Sum();
        Amount amountForPayment = totalAmountWithVAT - paidAmount;

        DocumentTotals documentTotals = new DocumentTotals()
        {
            SumOfInvoiceLineNetAmount = sumOfNetAmount,
            SumOfAllowancesOnDocumentLevel = sumOfAllowances,
            SumOfChargesOnDocumentLevel = sumOfCharges,
            InvoiceTotalAmountWithoutVAT = totalAmountWithoutVAT,
            InvoiceTotalAmountWithVAT = totalAmountWithVAT,
            PaidAmount = paidAmount,
            AmountDueForPayment = amountForPayment
        };

        Invoice invoice = new Invoice()
        {
            BuyerReference = buyerReference,
            CurrencyCode = currencyCode,
            Buyer = buyer,
            Seller = seller,
            InvoiceNumber = invoiceNumber,           
            InvoiceLines = lines,            
            IssueDate = issueDate,
            InvoiceTypeCode = invoiceTypeCode,
            VATBreakdowns = VATBreakdowns,
            DocumentTotals = documentTotals,
            PaymentInstructions = paymentInstructions,
        };

        if (allowances != null)
        {
            invoice.DocumentLevelAllowances = allowances;
        }

        if (charges != null)
        {
            invoice.DocumentLevelCharges = charges;
        }

        return invoice;
    }
    
}
