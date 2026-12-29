using Microsoft.EntityFrameworkCore;
using PriceAnalyze.Web.Models;

namespace PriceAnalyze.Web.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(PriceAnalyzeDbContext db)
    {
        if (!await db.MaterialTypes.AnyAsync())
            db.MaterialTypes.AddRange(new[] { "فلزی", "پلیمری", "الکترونیکی", "شیمیایی", "بسته‌بندی", "سایر" }.Select(x => new MaterialType { Name = x }));
        if (!await db.Units.AnyAsync())
            db.Units.AddRange(new[] {
                new UnitOfMeasure { Code = "KG", Name = "کیلوگرم" }, new UnitOfMeasure { Code = "GR", Name = "گرم" },
                new UnitOfMeasure { Code = "PCS", Name = "عدد" }, new UnitOfMeasure { Code = "M", Name = "متر" },
                new UnitOfMeasure { Code = "L", Name = "لیتر" }, new UnitOfMeasure { Code = "SET", Name = "دستگاه / ست" }
            });
        if (!await db.SupplySources.AnyAsync())
            db.SupplySources.AddRange(new[] { "تأمین‌کننده داخلی", "تأمین‌کننده خارجی", "شرکت‌های گروه", "تولید داخل کارخانه", "سایر" }.Select(x => new SupplySource { Name = x }));
        if (!await db.Currencies.AnyAsync())
            db.Currencies.AddRange(new[] {
                new Currency { Code = "IRR", Name = "ریال ایران", Symbol = "﷼", DefaultRateToIRR = 1m },
                new Currency { Code = "USD", Name = "دلار آمریکا", Symbol = "$", DefaultRateToIRR = 0m },
                new Currency { Code = "EUR", Name = "یورو", Symbol = "€", DefaultRateToIRR = 0m },
                new Currency { Code = "CNY", Name = "یوان چین", Symbol = "¥", DefaultRateToIRR = 0m },
                new Currency { Code = "AED", Name = "درهم امارات", Symbol = "د.إ", DefaultRateToIRR = 0m }
            });
        await db.SaveChangesAsync();
    }
}
