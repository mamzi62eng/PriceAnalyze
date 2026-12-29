using Microsoft.EntityFrameworkCore;
using PriceAnalyze.Web.Models;

namespace PriceAnalyze.Web.Data;

public sealed class PriceAnalyzeDbContext(DbContextOptions<PriceAnalyzeDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<MaterialType> MaterialTypes => Set<MaterialType>();
    public DbSet<UnitOfMeasure> Units => Set<UnitOfMeasure>();
    public DbSet<SupplySource> SupplySources => Set<SupplySource>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<ProductCosting> ProductCostings => Set<ProductCosting>();
    public DbSet<ProductCostingItem> ProductCostingItems => Set<ProductCostingItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Product>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<UnitOfMeasure>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<Currency>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<ProductCosting>().HasIndex(x => new { x.ProductId, x.Version }).IsUnique();
        modelBuilder.Entity<ProductCosting>().Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        modelBuilder.Entity<ProductCosting>().Property(x => x.TotalCostPerProductIRR).HasPrecision(20, 4);
        modelBuilder.Entity<ProductCostingItem>().HasOne(x => x.MaterialType).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ProductCostingItem>().HasOne(x => x.Unit).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ProductCostingItem>().HasOne(x => x.SupplySource).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ProductCostingItem>().HasOne(x => x.Currency).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Product>().HasOne(x => x.BaseUnit).WithMany().OnDelete(DeleteBehavior.Restrict);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties().Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
                property.SetPrecision(20);
        }
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties().Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
                property.SetScale(4);
        }
    }
}
