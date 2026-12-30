using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PriceAnalyze.Web.Data;
using PriceAnalyze.Web.Models;
using PriceAnalyze.Web.Services;
using PriceAnalyze.Web.ViewModels;

namespace PriceAnalyze.Web.Controllers;

public sealed class ProductsController(
    PriceAnalyzeDbContext db,
    AuditLogService audit,
    ILogger<ProductsController> logger) : Controller
{
    public async Task<IActionResult> Index()
    {
        var products = await db.Products
            .Include(x => x.BaseUnit)
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(products);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ProductEditViewModel();
        await PopulateUnitsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] ProductEditViewModel model)
    {
        // Read required values directly from the posted form as a defensive fallback
        // for deployments/views that may submit prefixed field names.
        await MergePostedProductFieldsAsync(model);

        // Normalize text before both validation and duplicate checking.
        model.Code = (model.Code ?? string.Empty).Trim();
        model.Name = (model.Name ?? string.Empty).Trim();
        model.Model = string.IsNullOrWhiteSpace(model.Model) ? null : model.Model.Trim();
        model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        RevalidateRequiredProductFields(model);

        if (!ModelState.IsValid)
        {
            await PopulateUnitsSafelyAsync(model);
            return View(model);
        }

        try
        {
            if (await db.Products.AnyAsync(x => x.Code == model.Code))
            {
                ModelState.AddModelError(nameof(model.Code), "این کد محصول قبلاً ثبت شده است. کد دیگری وارد کنید.");
                await PopulateUnitsSafelyAsync(model);
                return View(model);
            }

            if (model.BaseUnitId.HasValue &&
                !await db.Units.AnyAsync(x => x.Id == model.BaseUnitId.Value && x.IsActive))
            {
                ModelState.AddModelError(nameof(model.BaseUnitId), "واحد پایه انتخاب‌شده معتبر یا فعال نیست. لطفاً دوباره انتخاب کنید.");
                await PopulateUnitsSafelyAsync(model);
                return View(model);
            }

            var entity = new Product
            {
                Code = model.Code,
                Name = model.Name,
                Model = model.Model,
                Description = model.Description,
                BaseUnitId = model.BaseUnitId,
                IsActive = model.IsActive
            };

            db.Products.Add(entity);
            await db.SaveChangesAsync();

            // Audit logging is secondary to the product transaction. A failure in
            // the audit table must not make a successfully-created product appear unsaved.
            try
            {
                await audit.WriteAsync("ایجاد محصول", nameof(Product), entity.Id.ToString(), entity.Name);
            }
            catch (Exception auditException)
            {
                logger.LogError(auditException,
                    "Product {ProductId} was saved, but its audit record could not be written.", entity.Id);
                TempData["Warning"] = "محصول با موفقیت ذخیره شد، اما ثبت لاگ فعالیت با مشکل روبه‌رو شد. لطفاً لاگ سرور بررسی شود.";
            }

            TempData["Success"] = $"محصول «{entity.Name}» با کد {entity.Code} با موفقیت ثبت شد.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception,
                "Database update failed while creating a product. ProductCode={ProductCode}", model.Code);

            if (IsUniqueConstraintViolation(exception))
                ModelState.AddModelError(nameof(model.Code), "این کد محصول قبلاً در پایگاه داده ثبت شده است. کد دیگری وارد کنید.");
            else
                ModelState.AddModelError(string.Empty,
                    "ذخیره محصول در پایگاه داده انجام نشد. لطفاً اتصال SQL Server، دسترسی کاربر بانک و ساختار جدول Products را بررسی کنید.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception,
                "Unexpected error while creating a product. ProductCode={ProductCode}", model.Code);
            ModelState.AddModelError(string.Empty,
                "هنگام ثبت محصول خطای غیرمنتظره‌ای رخ داد. اطلاعات واردشده حفظ شده است؛ لطفاً پیام خطا را به مدیر سامانه اعلام کنید.");
        }

        await PopulateUnitsSafelyAsync(model);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await db.Products.FindAsync(id);
        if (entity is null) return NotFound();

        var model = new ProductEditViewModel
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            Model = entity.Model,
            Description = entity.Description,
            BaseUnitId = entity.BaseUnitId,
            IsActive = entity.IsActive
        };

        await PopulateUnitsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromForm] ProductEditViewModel model)
    {
        await MergePostedProductFieldsAsync(model);
        model.Code = (model.Code ?? string.Empty).Trim();
        model.Name = (model.Name ?? string.Empty).Trim();
        model.Model = string.IsNullOrWhiteSpace(model.Model) ? null : model.Model.Trim();
        model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        RevalidateRequiredProductFields(model);

        try
        {
            if (await db.Products.AnyAsync(x => x.Code == model.Code && x.Id != model.Id))
                ModelState.AddModelError(nameof(model.Code), "این کد محصول قبلاً ثبت شده است.");

            if (model.BaseUnitId.HasValue &&
                !await db.Units.AnyAsync(x => x.Id == model.BaseUnitId.Value && x.IsActive))
                ModelState.AddModelError(nameof(model.BaseUnitId), "واحد پایه انتخاب‌شده معتبر یا فعال نیست.");

            if (!ModelState.IsValid)
            {
                await PopulateUnitsSafelyAsync(model);
                return View(model);
            }

            var entity = await db.Products.FindAsync(model.Id);
            if (entity is null) return NotFound();

            entity.Code = model.Code;
            entity.Name = model.Name;
            entity.Model = model.Model;
            entity.Description = model.Description;
            entity.BaseUnitId = model.BaseUnitId;
            entity.IsActive = model.IsActive;
            await db.SaveChangesAsync();

            try
            {
                await audit.WriteAsync("ویرایش محصول", nameof(Product), entity.Id.ToString(), entity.Name);
            }
            catch (Exception auditException)
            {
                logger.LogError(auditException,
                    "Product {ProductId} was updated, but its audit record could not be written.", entity.Id);
                TempData["Warning"] = "تغییرات محصول ذخیره شد، اما ثبت لاگ فعالیت با مشکل روبه‌رو شد.";
            }

            TempData["Success"] = "تغییرات محصول با موفقیت ذخیره شد.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Database update failed while editing product {ProductId}.", model.Id);
            ModelState.AddModelError(string.Empty, IsUniqueConstraintViolation(exception)
                ? "کد محصول تکراری است. کد دیگری وارد کنید."
                : "ذخیره تغییرات در پایگاه داده انجام نشد. لطفاً اتصال و دسترسی SQL Server را بررسی کنید.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error while editing product {ProductId}.", model.Id);
            ModelState.AddModelError(string.Empty, "هنگام ذخیره تغییرات خطای غیرمنتظره‌ای رخ داد.");
        }

        await PopulateUnitsSafelyAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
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
        try
        {
            await audit.WriteAsync("حذف/غیرفعال‌سازی محصول", nameof(Product), id.ToString(), entity.Name);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Audit log could not be written for product deletion/deactivation {ProductId}.", id);
            TempData["Warning"] = "عملیات محصول انجام شد، اما ثبت لاگ فعالیت ناموفق بود.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task MergePostedProductFieldsAsync(ProductEditViewModel model)
    {
        if (!Request.HasFormContentType)
        {
            logger.LogWarning(
                "Product form request does not have a form content type. ContentType={ContentType}",
                Request.ContentType);
            ModelState.AddModelError(string.Empty,
                "اطلاعات فرم به شکل قابل‌قبول به سرور ارسال نشده است. صفحه را تازه‌سازی و دوباره تلاش کنید.");
            return;
        }

        var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
        // Log only field names, never user-entered values.
        logger.LogInformation("Product form posted field names: {FieldNames}", string.Join(", ", form.Keys));

        var postedCode = ReadPostedField(form, nameof(model.Code));
        var postedName = ReadPostedField(form, nameof(model.Name));

        if (postedCode.Found) model.Code = postedCode.Value ?? string.Empty;
        if (postedName.Found) model.Name = postedName.Value ?? string.Empty;

        if (!postedCode.Found || !postedName.Found)
        {
            logger.LogWarning(
                "Required product form fields were not present. CodeFound={CodeFound}; NameFound={NameFound}",
                postedCode.Found, postedName.Found);
            ModelState.AddModelError(string.Empty,
                "فیلدهای کد و نام محصول از فرم دریافت نشدند. صفحه را با Ctrl+F5 تازه‌سازی کنید؛ در صورت تداوم مشکل، نام کلیدهای فرم در لاگ سرور ثبت شده است.");
        }
    }

    private static (bool Found, string? Value) ReadPostedField(IFormCollection form, string fieldName)
    {
        // Prefer the exact HTML field name; then accept a model-prefixed name such
        // as Product.Code, Input.Code or ProductEditViewModel.Code.
        foreach (var key in form.Keys)
        {
            if (string.Equals(key, fieldName, StringComparison.OrdinalIgnoreCase))
                return (true, form[key].FirstOrDefault());
        }

        var suffix = "." + fieldName;
        foreach (var key in form.Keys)
        {
            if (key.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                return (true, form[key].FirstOrDefault());
        }

        return (false, null);
    }

    private void RevalidateRequiredProductFields(ProductEditViewModel model)
    {
        // Remove stale ModelState entries created by model binding (including any
        // prefixed aliases), then validate the final values read from the form.
        RevalidateField(model, nameof(model.Code), model.Code);
        RevalidateField(model, nameof(model.Name), model.Name);
    }

    private void RevalidateField(ProductEditViewModel model, string fieldName, string value)
    {
        var staleKeys = ModelState.Keys
            .Where(key => string.Equals(key, fieldName, StringComparison.OrdinalIgnoreCase)
                || key.EndsWith("." + fieldName, StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var key in staleKeys)
            ModelState.Remove(key);

        var validationContext = new ValidationContext(model) { MemberName = fieldName };
        var validationResults = new List<ValidationResult>();
        Validator.TryValidateProperty(value, validationContext, validationResults);

        foreach (var result in validationResults)
            ModelState.AddModelError(fieldName, result.ErrorMessage ?? "مقدار واردشده معتبر نیست.");
    }

    private async Task PopulateUnitsAsync(ProductEditViewModel model)
    {
        model.Units = await db.Units
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem(x.Name, x.Id.ToString()))
            .ToListAsync();
    }

    private async Task PopulateUnitsSafelyAsync(ProductEditViewModel model)
    {
        try
        {
            await PopulateUnitsAsync(model);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not reload active units for the product form.");
            model.Units = new List<SelectListItem>();
        }
    }

    private static bool IsUniqueConstraintViolation(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is SqlException sqlException && sqlException.Number is 2601 or 2627)
                return true;
        }

        return false;
    }
}
