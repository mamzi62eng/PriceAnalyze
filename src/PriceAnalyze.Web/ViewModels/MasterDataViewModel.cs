using PriceAnalyze.Web.Models;

namespace PriceAnalyze.Web.ViewModels;

public sealed class MasterDataViewModel
{
    public List<MaterialType> MaterialTypes { get; set; } = new();
    public List<UnitOfMeasure> Units { get; set; } = new();
    public List<SupplySource> SupplySources { get; set; } = new();
    public List<Currency> Currencies { get; set; } = new();
}
