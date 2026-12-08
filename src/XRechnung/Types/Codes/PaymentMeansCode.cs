namespace XRechnung;

/// <summary>
/// Payment means code
/// <br /><br />
/// Die Codeliste basiert auf der Codeliste 4461 (Payment means code) des United Trade Data Interchange Directory (UNTDID). Sie ist konform zur DIN EN16931-1:2017 und zu dem darauf basierenden Standard XRechnung. EN16931-3-2, 3-3, 3-4 Annex A definiert Verwendungsweisen dieser Liste.
/// <br /><br />
/// https://www.xrepository.de/details/urn:xoev-de:xrechnung:codeliste:untdid.4461_3
/// </summary>
public record class PaymentMeansCode : Code
{
    /// <summary>
    /// Not defined legally enforceable agreement between two or more parties (expressing a contractual right or a right to the payment of money).
    /// </summary>
    public static PaymentMeansCode Undefined => new() { Value = "1" };
    
    /// <summary>
    /// Payment by currency (including bills and coins) in circulation, including checking account deposits.
    /// </summary>
    public static PaymentMeansCode Cash => new() { Value = "10" };
    
    /// <summary>
    /// Payment by credit movement of funds from one account to another.
    /// </summary>
    public static PaymentMeansCode CreditTransfer => new() { Value = "30" };
    
    /// <summary>
    /// Payment made by means of credit card.
    /// </summary>
    public static PaymentMeansCode CreditCard => new() { Value = "54" };
    
    /// <summary>
    /// Payment made by means of debit card.
    /// </summary>
    public static PaymentMeansCode DebitCard => new() { Value = "55" };
    
    /// <summary>
    /// Credit transfer inside the Single Euro Payment Area (SEPA) system.
    /// </summary>
    public static PaymentMeansCode SEPA_CreditTransfer => new() { Value = "58" };
    
    /// <summary>
    /// Direct debit inside the Single Euro Payment Area (SEPA) system.
    /// </summary>
    public static PaymentMeansCode SEPA_DirectDebit => new() { Value = "59" };
    
    /// <summary>
    /// Payment will be made or has been made by an online payment service.
    /// </summary>
    public static PaymentMeansCode OnlinePayment => new() { Value = "68" };

}
