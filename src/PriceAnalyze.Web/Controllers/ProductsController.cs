using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PriceAnalyze.Web.Data;
using PriceAnalyze.Web.Models;
using PriceAnalyze.Web.Services;
using PriceAnalyze.Web.ViewModels;

namespace PriceAnalyze.Web.Controllers;

public sealed class ProductsController(PriceAnalyzeDbContext db, AuditLogService audit) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Products.Include(x => x.BaseUnit).OrderBy(x => x.Name).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ProductEditViewModel();
        await PopulateUnitsAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductEditViewModel model)
    {
        if (await db.Products.AnyAsync(x => x.Code == model.Code)) ModelState.AddModelError(nameof(model.Code), "این کد محصول قبلاً ثبت شده است.");
        if (!ModelState.IsValid) { await PopulateUnitsAsync(model); return View(model); }
        var entity = new Product { Code = model.Code.Trim(), Name = model.Name.Trim(), Model = model.Model, Description = model.Description, BaseUnitId = model.BaseUnitId, IsActive = model.IsActive };
        db.Products.Add(entity);
        await db.SaveChangesAsync();
        await audit.WriteAsync("ایجاد محصول", nameof(Product), entity.Id.ToString(), entity.Name);
        TempData["Success"] = "محصول با موفقیت ثبت شد.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await db.Products.FindAsync(id);
        if (entity is null) return NotFound();
        var model = new ProductEditViewModel { Id = entity.Id, Code = entity.Code, Name = entity.Name, Model = entity.Model, Description = entity.Description, BaseUnitId = entity.BaseUnitId, IsActive = entity.IsActive };
        await PopulateUnitsAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductEditViewModel model)
    {
        if (await db.Products.AnyAsync(x => x.Code == model.Code && x.Id != model.Id)) ModelState.AddModelError(nameof(model.Code), "این کد محصول قبلاً ثبت شده است.");
        if (!ModelState.IsValid) { await PopulateUnitsAsync(model); return View(model); }
        var entity = await db.Products.FindAsync(model.Id);
        if (entity is null) return NotFound();
        entity.Code = model.Code.Trim(); entity.Name = model.Name.Trim(); entity.Model = model.Model;
        entity.Description = model.Description; entity.BaseUnitId = model.BaseUnitId; entity.IsActive = model.IsActive;
        await db.SaveChangesAsync();
        await audit.WriteAsync("ویرایش محصول", nameof(Product), entity.Id.ToString(), entity.Name);
        TempData["Success"] = "تغییرات محصول ذخیره شد.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Products.Include(x => x.Costings).FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null) return NotFound();
        if (entity.Costings.Count > 0)
        {
            entity.IsActive = false;
            TempData["Success"] = "محصول دارای سابقه بهای تمام‌شده است؛ به‌جای حذف، غیرفعال شد.";
        }
        else
        {
            db.Products.Remove(entity);
            TempData["Success"] = "محصول حذف شد.";
        }
        await db.SaveChangesAsync();
        await audit.WriteAsync("حذف/غیرفعال‌سازی محصول", nameof(Product), id.ToString(), entity.Name);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateUnitsAsync(ProductEditViewModel model) =>
        model.Units = await db.Units.Where(x => x.IsActive).OrderBy(x => x.Name)
            .Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
}
