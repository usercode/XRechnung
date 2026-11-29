using System.Globalization;

namespace XRechnung;

/// <summary>
/// Mit diesem Datentyp wird der dem Preis eines Einzelpostens entsprechende Betrag abgebildet. Dieser Geldwert kann mit der jeweiligen Mengenangabe zum Einzelposten multipliziert werden. Der Datentyp basiert auf dem Typ „Unit Price Amount“, wie in ISO 15000-5:2014 Anhang B definiert.
/// </summary>
public record class UnitPriceAmount
{
    /// <summary>
    /// Eine Gleitkommazahl ohne Limitierung der Nachkommastellen.
    /// </summary>
    public required decimal Value { get; init; }

    public required CurrencyCode CurrencyCode { get; init; }

    public override string ToString()
    {
        return FormattableString.Invariant($"{Value} {CurrencyCode}");
    }
}
