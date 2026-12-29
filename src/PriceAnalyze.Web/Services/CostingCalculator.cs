using PriceAnalyze.Web.ViewModels;

namespace PriceAnalyze.Web.Services;

/// <summary>Centralized and deterministic costing formulas. All result amounts are stored in IRR.</summary>
public sealed class CostingCalculator
{
    public CostingLineCalculation Calculate(CostingItemInputModel item)
    {
        var unitPriceIrr = decimal.Round(item.UnitPrice * item.ExchangeRateToIRR, 4, MidpointRounding.AwayFromZero);
        var wasteUnitPriceIrr = unitPriceIrr;
        var wasteValue = decimal.Round(item.RecyclableWasteQuantity * wasteUnitPriceIrr, 4, MidpointRounding.AwayFromZero);
        var materialCost = decimal.Round(item.GrossQuantity * unitPriceIrr, 4, MidpointRounding.AwayFromZero);
        var netComponentCost = decimal.Round(materialCost - wasteValue, 4, MidpointRounding.AwayFromZero);
        var total = decimal.Round(netComponentCost * item.ConsumptionCoefficient, 4, MidpointRounding.AwayFromZero);

        return new CostingLineCalculation
        {
            Input = item,
            UnitPriceIRR = unitPriceIrr,
            RecyclableWasteUnitPriceIRR = wasteUnitPriceIrr,
            RecyclableWasteValueIRR = wasteValue,
            MaterialConsumptionCostIRR = materialCost,
            NetComponentCostIRR = netComponentCost,
            TotalCostPerProductIRR = total
        };
    }
}
