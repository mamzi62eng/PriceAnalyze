using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PriceAnalyze.Web.Data;
using PriceAnalyze.Web.Models;
using PriceAnalyze.Web.Services;
using PriceAnalyze.Web.ViewModels;

namespace PriceAnalyze.Web.Controllers;

public sealed class MasterDataController(PriceAnalyzeDbContext db, AuditLogService audit) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = new MasterDataViewModel
        {
            MaterialTypes = await db.MaterialTypes.OrderBy(x => x.Name).ToListAsync(),
            Units = await db.Units.OrderBy(x => x.Name).ToListAsync(),
            SupplySources = await db.SupplySources.OrderBy(x => x.Name).ToListAsync(),
            Currencies = await db.Currencies.OrderBy(x => x.Code).ToListAsync()
        };
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMaterialType(string name, string? description)
    {
        if (!string.IsNullOrWhiteSpace(name)) { var e = new MaterialType { Name = name.Trim(), Description = description?.Trim() }; db.MaterialTypes.Add(e); await db.SaveChangesAsync(); await audit.WriteAsync("افزودن نوع مواد", nameof(MaterialType), e.Id.ToString(), e.Name); TempData["Success"] = "نوع مواد ثبت شد."; }
        return RedirectToAction(nameof(Index), new { tab = "materials" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateMaterialType(int id, string name, string? description, bool? isActive = null)
    {
        var e = await db.MaterialTypes.FindAsync(id); if (e is null) return NotFound();
        if (!string.IsNullOrWhiteSpace(name)) { e.Name = name.Trim(); e.Description = description?.Trim(); e.IsActive = isActive ?? false; await db.SaveChangesAsync(); await audit.WriteAsync("ویرایش نوع مواد", nameof(MaterialType), id.ToString(), e.Name); }
        return RedirectToAction(nameof(Index), new { tab = "materials" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddUnit(string code, string name)
    {
        if (!string.IsNullOrWhiteSpace(code) && !string.IsNullOrWhiteSpace(name) && !await db.Units.AnyAsync(x => x.Code == code.Trim().ToUpper())) { var e = new UnitOfMeasure { Code = code.Trim().ToUpper(), Name = name.Trim() }; db.Units.Add(e); await db.SaveChangesAsync(); await audit.WriteAsync("افزودن واحد سنجش", nameof(UnitOfMeasure), e.Id.ToString(), e.Name); TempData["Success"] = "واحد سنجش ثبت شد."; }
        else TempData["Error"] = "کد واحد تکراری یا اطلاعات ناقص است.";
        return RedirectToAction(nameof(Index), new { tab = "units" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUnit(int id, string code, string name, bool? isActive = null)
    {
        var e = await db.Units.FindAsync(id); if (e is null) return NotFound();
        if (!string.IsNullOrWhiteSpace(code) && !string.IsNullOrWhiteSpace(name) && !await db.Units.AnyAsync(x => x.Code == code.Trim().ToUpper() && x.Id != id)) { e.Code = code.Trim().ToUpper(); e.Name = name.Trim(); e.IsActive = isActive ?? false; await db.SaveChangesAsync(); await audit.WriteAsync("ویرایش واحد سنجش", nameof(UnitOfMeasure), id.ToString(), e.Name); }
        return RedirectToAction(nameof(Index), new { tab = "units" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSupplySource(string name)
    {
        if (!string.IsNullOrWhiteSpace(name)) { var e = new SupplySource { Name = name.Trim() }; db.SupplySources.Add(e); await db.SaveChangesAsync(); await audit.WriteAsync("افزودن منبع تأمین", nameof(SupplySource), e.Id.ToString(), e.Name); TempData["Success"] = "منبع تأمین ثبت شد."; }
        return RedirectToAction(nameof(Index), new { tab = "sources" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSupplySource(int id, string name, bool? isActive = null)
    {
        var e = await db.SupplySources.FindAsync(id); if (e is null) return NotFound();
        if (!string.IsNullOrWhiteSpace(name)) { e.Name = name.Trim(); e.IsActive = isActive ?? false; await db.SaveChangesAsync(); await audit.WriteAsync("ویرایش منبع تأمین", nameof(SupplySource), id.ToString(), e.Name); }
        return RedirectToAction(nameof(Index), new { tab = "sources" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCurrency(string code, string name, string? symbol, decimal defaultRateToIRR)
    {
        code = (code ?? "").Trim().ToUpper();
        if (!string.IsNullOrWhiteSpace(code) && !string.IsNullOrWhiteSpace(name) && !await db.Currencies.AnyAsync(x => x.Code == code)) { var e = new Currency { Code = code, Name = name.Trim(), Symbol = symbol, DefaultRateToIRR = defaultRateToIRR }; db.Currencies.Add(e); await db.SaveChangesAsync(); await audit.WriteAsync("افزودن ارز", nameof(Currency), e.Id.ToString(), e.Code); TempData["Success"] = "ارز ثبت شد."; }
        else TempData["Error"] = "کد ارز تکراری یا اطلاعات ناقص است.";
        return RedirectToAction(nameof(Index), new { tab = "currencies" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCurrency(int id, string code, string name, string? symbol, decimal defaultRateToIRR, bool? isActive = null)
    {
        var e = await db.Currencies.FindAsync(id); if (e is null) return NotFound();
        code = (code ?? "").Trim().ToUpper();
        if (!string.IsNullOrWhiteSpace(code) && !string.IsNullOrWhiteSpace(name) && !await db.Currencies.AnyAsync(x => x.Code == code && x.Id != id)) { e.Code = code; e.Name = name.Trim(); e.Symbol = symbol; e.DefaultRateToIRR = defaultRateToIRR; e.IsActive = isActive ?? false; await db.SaveChangesAsync(); await audit.WriteAsync("ویرایش ارز", nameof(Currency), id.ToString(), e.Code); }
        return RedirectToAction(nameof(Index), new { tab = "currencies" });
    }
}
