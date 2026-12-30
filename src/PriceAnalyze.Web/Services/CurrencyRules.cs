using PriceAnalyze.Web.Models;

namespace PriceAnalyze.Web.Services;

/// <summary>Rules for currencies whose unit is already the system's base currency (IRR).</summary>
public static class CurrencyRules
{
    public static bool IsIranianRial(Currency currency)
    {
        ArgumentNullException.ThrowIfNull(currency);

        var code = (currency.Code ?? string.Empty).Trim();
        if (code.Equals("IRR", StringComparison.OrdinalIgnoreCase)
            || code.Equals("RIAL", StringComparison.OrdinalIgnoreCase))
            return true;

        var name = (currency.Name ?? string.Empty)
            .Trim()
            .Replace('ي', 'ی')
            .Replace('ك', 'ک');

        if (name.Equals("ریال", StringComparison.OrdinalIgnoreCase)
            || name.Equals("ریال ایران", StringComparison.OrdinalIgnoreCase)
            || name.Equals("ریال ایرانی", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Iranian Rial", StringComparison.OrdinalIgnoreCase)
            || name.Contains("ریال ایران", StringComparison.OrdinalIgnoreCase))
            return true;

        var symbol = (currency.Symbol ?? string.Empty).Trim();
        return symbol.Contains("﷼", StringComparison.Ordinal)
            || symbol.Equals("ریال", StringComparison.OrdinalIgnoreCase);
    }
}
