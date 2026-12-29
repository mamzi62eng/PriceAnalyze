using System.ComponentModel.DataAnnotations;

namespace PriceAnalyze.Web.Models;

public sealed class Product
{
    public int Id { get; set; }
    [Required, MaxLength(40)] public string Code { get; set; } = "";
    [Required, MaxLength(200)] public string Name { get; set; } = "";
    [MaxLength(100)] public string? Model { get; set; }
    [MaxLength(1000)] public string? Description { get; set; }
    public int? BaseUnitId { get; set; }
    public UnitOfMeasure? BaseUnit { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<ProductCosting> Costings { get; set; } = new List<ProductCosting>();
}

public sealed class MaterialType
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(300)] public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class UnitOfMeasure
{
    public int Id { get; set; }
    [Required, MaxLength(20)] public string Code { get; set; } = "";
    [Required, MaxLength(80)] public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public sealed class SupplySource
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public sealed class Currency
{
    public int Id { get; set; }
    [Required, MaxLength(5)] public string Code { get; set; } = "";
    [Required, MaxLength(60)] public string Name { get; set; } = "";
    [MaxLength(10)] public string? Symbol { get; set; }
    /// <summary>Default rate expressed as IRR for one unit of this currency. Zero means rate must be entered for each costing.</summary>
    public decimal DefaultRateToIRR { get; set; }
    public bool IsActive { get; set; } = true;
}

public enum CostingStatus { Finalized = 1 }

public sealed class ProductCosting
{
    public long Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Version { get; set; }
    public CostingStatus Status { get; set; } = CostingStatus.Finalized;
    public decimal TotalCostPerProductIRR { get; set; }
    [MaxLength(1000)] public string? Notes { get; set; }
    [MaxLength(200)] public string CreatedBy { get; set; } = "system";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<ProductCostingItem> Items { get; set; } = new List<ProductCostingItem>();
}

public sealed class ProductCostingItem
{
    public long Id { get; set; }
    public long ProductCostingId { get; set; }
    public ProductCosting ProductCosting { get; set; } = null!;
    [Required, MaxLength(200)] public string Name { get; set; } = "";
    [MaxLength(200)] public string? ComponentName { get; set; }
    public int MaterialTypeId { get; set; }
    public MaterialType MaterialType { get; set; } = null!;
    public int UnitOfMeasureId { get; set; }
    public UnitOfMeasure Unit { get; set; } = null!;
    public decimal NetQuantity { get; set; }
    public decimal GrossQuantity { get; set; }
    public int SupplySourceId { get; set; }
    public SupplySource SupplySource { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public int CurrencyId { get; set; }
    public Currency Currency { get; set; } = null!;
    public decimal ExchangeRateToIRR { get; set; }
    public decimal UnitPriceIRR { get; set; }
    public decimal RecyclableWasteQuantity { get; set; }
    public decimal RecyclableWasteUnitPriceIRR { get; set; }
    public decimal RecyclableWasteValueIRR { get; set; }
    public decimal MaterialConsumptionCostIRR { get; set; }
    public decimal NetComponentCostIRR { get; set; }
    public decimal ConsumptionCoefficient { get; set; } = 1m;
    public decimal TotalCostPerProductIRR { get; set; }
}

public sealed class AuditLog
{
    public long Id { get; set; }
    [Required, MaxLength(100)] public string Action { get; set; } = "";
    [MaxLength(100)] public string? EntityName { get; set; }
    [MaxLength(100)] public string? EntityId { get; set; }
    [MaxLength(2000)] public string? Details { get; set; }
    [MaxLength(200)] public string UserName { get; set; } = "system";
    [MaxLength(64)] public string? IpAddress { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
