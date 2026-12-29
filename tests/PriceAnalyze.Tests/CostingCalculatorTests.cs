using PriceAnalyze.Web.Services;
using PriceAnalyze.Web.ViewModels;
using Xunit;

namespace PriceAnalyze.Tests;

public sealed class CostingCalculatorTests
{
    private readonly CostingCalculator _calculator = new();

    [Fact]
    public void Calculate_ConvertsCurrency_DeductsRecyclableWaste_AndAppliesCoefficient()
    {
        var input = new CostingItemInputModel
        {
            Name = "آزمون مواد",
            NetQuantity = 1.8m,
            GrossQuantity = 2m,
            UnitPrice = 2.5m,
            ExchangeRateToIRR = 10_000m,
            RecyclableWasteQuantity = 0.2m,
            ConsumptionCoefficient = 1.5m
        };

        var result = _calculator.Calculate(input);

        Assert.Equal(25_000m, result.UnitPriceIRR);
        Assert.Equal(5_000m, result.RecyclableWasteValueIRR);
        Assert.Equal(50_000m, result.MaterialConsumptionCostIRR);
        Assert.Equal(45_000m, result.NetComponentCostIRR);
        Assert.Equal(67_500m, result.TotalCostPerProductIRR);
    }

    [Fact]
    public void Calculate_UsesFourDecimalPlacesForIntermediateValues()
    {
        var input = new CostingItemInputModel
        {
            UnitPrice = 1m,
            ExchangeRateToIRR = 1.333333m,
            GrossQuantity = 1m,
            RecyclableWasteQuantity = 0m,
            ConsumptionCoefficient = 1m
        };

        var result = _calculator.Calculate(input);

        Assert.Equal(1.3333m, result.UnitPriceIRR);
        Assert.Equal(1.3333m, result.TotalCostPerProductIRR);
    }
}
