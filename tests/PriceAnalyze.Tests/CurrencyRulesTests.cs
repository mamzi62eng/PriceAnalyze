using PriceAnalyze.Web.Models;
using PriceAnalyze.Web.Services;
using Xunit;

namespace PriceAnalyze.Tests;

public sealed class CurrencyRulesTests
{
    [Theory]
    [InlineData("IRR", "Iranian Rial", "")]
    [InlineData("RIAL", "ریال ایران", "")]
    [InlineData("XXX", "ریال", "")]
    [InlineData("XXX", "عملة محلية", "﷼")]
    public void IsIranianRial_RecognizesIranianRialDefinitions(string code, string name, string symbol)
    {
        var currency = new Currency { Code = code, Name = name, Symbol = symbol };

        Assert.True(CurrencyRules.IsIranianRial(currency));
    }

    [Fact]
    public void IsIranianRial_DoesNotClassifyForeignCurrencyAsRial()
    {
        var currency = new Currency { Code = "USD", Name = "US Dollar", Symbol = "$" };

        Assert.False(CurrencyRules.IsIranianRial(currency));
    }
}
