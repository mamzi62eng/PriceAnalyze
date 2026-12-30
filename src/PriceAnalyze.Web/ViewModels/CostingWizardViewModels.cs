using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PriceAnalyze.Web.ViewModels;

public sealed class SelectProductViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "یک محصول انتخاب کنید.")]
    public int ProductId { get; set; }
    public List<SelectListItem> Products { get; set; } = new();
}

public sealed class CostingItemInputModel
{
    [Required(ErrorMessage = "نام ماده یا قطعه الزامی است."), StringLength(200)] public string Name { get; set; } = "";
    [StringLength(200)] public string? ComponentName { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "نوع مواد را انتخاب کنید.")] public int MaterialTypeId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "واحد سنجش را انتخاب کنید.")] public int UnitOfMeasureId { get; set; }
    [Range(typeof(decimal), "0.0001", "999999999999", ErrorMessage = "مقدار خالص باید بزرگ‌تر از صفر باشد.")] public decimal NetQuantity { get; set; }
    [Range(typeof(decimal), "0.0001", "999999999999", ErrorMessage = "مقدار ناخالص باید بزرگ‌تر از صفر باشد.")] public decimal GrossQuantity { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "منبع تأمین را انتخاب کنید.")] public int SupplySourceId { get; set; }
    [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "قیمت واحد نامعتبر است.")] public decimal UnitPrice { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "ارز را انتخاب کنید.")] public int CurrencyId { get; set; }
    [Range(typeof(decimal), "0.00000001", "999999999999", ErrorMessage = "نرخ تبدیل باید بزرگ‌تر از صفر باشد.")] public decimal ExchangeRateToIRR { get; set; }
    [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "مقدار ضایعات نامعتبر است.")] public decimal RecyclableWasteQuantity { get; set; }
    [Range(typeof(decimal), "0.0001", "999999999999", ErrorMessage = "ضریب مصرف باید بزرگ‌تر از صفر باشد.")] public decimal ConsumptionCoefficient { get; set; } = 1m;
}

public sealed class CostingItemsViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public List<CostingItemInputModel> Items { get; set; } = new();
    public List<SelectListItem> MaterialTypes { get; set; } = new();
    public List<SelectListItem> Units { get; set; } = new();
    public List<SelectListItem> SupplySources { get; set; } = new();
    public List<SelectListItem> Currencies { get; set; } = new();
    public Dictionary<int, decimal> CurrencyRates { get; set; } = new();
    public List<int> RialCurrencyIds { get; set; } = new();
}

public sealed class CostingLineCalculation
{
    public CostingItemInputModel Input { get; set; } = new();
    public string MaterialTypeName { get; set; } = "";
    public string UnitName { get; set; } = "";
    public string SupplySourceName { get; set; } = "";
    public string CurrencyCode { get; set; } = "";
    public decimal UnitPriceIRR { get; set; }
    public decimal RecyclableWasteUnitPriceIRR { get; set; }
    public decimal RecyclableWasteValueIRR { get; set; }
    public decimal MaterialConsumptionCostIRR { get; set; }
    public decimal NetComponentCostIRR { get; set; }
    public decimal TotalCostPerProductIRR { get; set; }
}

public sealed class CostingPreviewViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public List<CostingLineCalculation> Lines { get; set; } = new();
    public decimal TotalCostPerProductIRR => Lines.Sum(x => x.TotalCostPerProductIRR);
}
