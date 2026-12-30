using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PriceAnalyze.Web.Data;
using PriceAnalyze.Web.Models;
using PriceAnalyze.Web.Services;
using PriceAnalyze.Web.ViewModels;

namespace PriceAnalyze.Web.Controllers;

public sealed class CostingWizardController(
    PriceAnalyzeDbContext db,
    CostingCalculator calculator,
    AuditLogService audit) : Controller
{
    [HttpGet]
    public async Task<IActionResult> SelectProduct()
    {
        var model = new SelectProductViewModel
        {
            Products = await db.Products.Where(x => x.IsActive).OrderBy(x => x.Name)
                .Select(x => new SelectListItem($"{x.Code} - {x.Name}", x.Id.ToString())).ToListAsync()
        };
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SelectProduct(SelectProductViewModel model)
    {
        var product = await db.Products.FirstOrDefaultAsync(x => x.Id == model.ProductId && x.IsActive);
        if (product is null) ModelState.AddModelError(nameof(model.ProductId), "محصول انتخاب‌شده معتبر نیست.");
        if (!ModelState.IsValid)
        {
            model.Products = await db.Products.Where(x => x.IsActive).OrderBy(x => x.Name)
                .Select(x => new SelectListItem($"{x.Code} - {x.Name}", x.Id.ToString())).ToListAsync();
            return View(model);
        }
        HttpContext.Session.SetWizard(new CostingWizardState
        {
            ProductId = product!.Id,
            Items = new List<CostingItemInputModel>
            {
                new()
                {
                    NetQuantity = 1m,
                    GrossQuantity = 1m,
                    ConsumptionCoefficient = 1m
                }
            }
        });
        return RedirectToAction(nameof(Items));
    }

    [HttpGet]
    public async Task<IActionResult> Items()
    {
        var state = HttpContext.Session.GetWizard();
        if (state is null) return RedirectToAction(nameof(SelectProduct));
        var product = await db.Products.FindAsync(state.ProductId);
        if (product is null) { HttpContext.Session.ClearWizard(); return RedirectToAction(nameof(SelectProduct)); }
        var model = new CostingItemsViewModel { ProductId = product.Id, ProductName = product.Name, Items = state.Items };
        await PopulateLookupsAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Items(CostingItemsViewModel model)
    {
        var state = HttpContext.Session.GetWizard();
        if (state is null) return RedirectToAction(nameof(SelectProduct));
        var product = await db.Products.FindAsync(state.ProductId);
        if (product is null) { HttpContext.Session.ClearWizard(); return RedirectToAction(nameof(SelectProduct)); }
        model.ProductId = product.Id;
        model.ProductName = product.Name;
        model.Items ??= new List<CostingItemInputModel>();
        if (model.Items.Count == 0) ModelState.AddModelError(nameof(model.Items), "حداقل یک ردیف ماده یا قطعه باید ثبت شود.");
        var currencyIds = model.Items.Select(x => x.CurrencyId).Distinct().ToArray();
        var activeCurrencies = await db.Currencies
            .Where(x => currencyIds.Contains(x.Id) && x.IsActive)
            .ToDictionaryAsync(x => x.Id);

        for (var i = 0; i < model.Items.Count; i++)
        {
            var item = model.Items[i];
            if (!activeCurrencies.TryGetValue(item.CurrencyId, out var selectedCurrency))
            {
                ModelState.AddModelError($"Items[{i}].CurrencyId", "ارز انتخاب‌شده معتبر یا فعال نیست.");
            }
            else if (CurrencyRules.IsIranianRial(selectedCurrency))
            {
                // Rial is already the base currency; never accept a user-entered rate for it.
                item.ExchangeRateToIRR = 1m;
                ModelState.Remove($"Items[{i}].ExchangeRateToIRR");
            }

            if (item.GrossQuantity < item.NetQuantity)
                ModelState.AddModelError($"Items[{i}].GrossQuantity", "مقدار ناخالص نمی‌تواند کمتر از مقدار خالص باشد.");
            if (item.RecyclableWasteQuantity > item.GrossQuantity)
                ModelState.AddModelError($"Items[{i}].RecyclableWasteQuantity", "ضایعات قابل بازیافت نمی‌تواند از مقدار ناخالص بیشتر باشد.");
            if (item.ExchangeRateToIRR <= 0)
                ModelState.AddModelError($"Items[{i}].ExchangeRateToIRR", "نرخ تبدیل ارز باید بزرگ‌تر از صفر باشد.");
        }
        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync(model);
            return View(model);
        }
        HttpContext.Session.SetWizard(new CostingWizardState { ProductId = product.Id, Items = model.Items });
        return RedirectToAction(nameof(Preview));
    }

    [HttpGet]
    public async Task<IActionResult> Preview()
    {
        var state = HttpContext.Session.GetWizard();
        if (state is null || state.Items.Count == 0) return RedirectToAction(nameof(SelectProduct));
        var product = await db.Products.FindAsync(state.ProductId);
        if (product is null) return RedirectToAction(nameof(SelectProduct));
        return View(await BuildPreviewAsync(product, state.Items));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm()
    {
        var state = HttpContext.Session.GetWizard();
        if (state is null || state.Items.Count == 0) return RedirectToAction(nameof(SelectProduct));
        var product = await db.Products.FindAsync(state.ProductId);
        if (product is null) return NotFound();

        var confirmCurrencyIds = state.Items.Select(x => x.CurrencyId).Distinct().ToArray();
        var confirmCurrencies = await db.Currencies
            .Where(x => confirmCurrencyIds.Contains(x.Id) && x.IsActive)
            .ToDictionaryAsync(x => x.Id);

        foreach (var item in state.Items)
        {
            if (!confirmCurrencies.TryGetValue(item.CurrencyId, out var selectedCurrency)
                || item.GrossQuantity < item.NetQuantity
                || item.RecyclableWasteQuantity > item.GrossQuantity)
            {
                TempData["Error"] = "اطلاعات ویزارد معتبر نیست یا یکی از ارزهای انتخاب‌شده غیرفعال شده است. لطفاً اطلاعات را بازبینی کنید.";
                return RedirectToAction(nameof(Items));
            }

            if (CurrencyRules.IsIranianRial(selectedCurrency))
                item.ExchangeRateToIRR = 1m;
            else if (item.ExchangeRateToIRR <= 0)
            {
                TempData["Error"] = "ضریب تبدیل ارز باید بزرگ‌تر از صفر باشد.";
                return RedirectToAction(nameof(Items));
            }
        }

        var preview = await BuildPreviewAsync(product, state.Items);
        var version = (await db.ProductCostings.Where(x => x.ProductId == product.Id).MaxAsync(x => (int?)x.Version) ?? 0) + 1;
        var costing = new ProductCosting
        {
            ProductId = product.Id,
            Version = version,
            TotalCostPerProductIRR = preview.TotalCostPerProductIRR,
            CreatedBy = User.Identity?.Name ?? "کاربر سامانه",
            CreatedAtUtc = DateTime.UtcNow
        };

        foreach (var line in preview.Lines)
        {
            var input = line.Input;
            costing.Items.Add(new ProductCostingItem
            {
                Name = input.Name.Trim(), ComponentName = input.ComponentName,
                MaterialTypeId = input.MaterialTypeId, UnitOfMeasureId = input.UnitOfMeasureId,
                NetQuantity = input.NetQuantity, GrossQuantity = input.GrossQuantity,
                SupplySourceId = input.SupplySourceId, UnitPrice = input.UnitPrice,
                CurrencyId = input.CurrencyId, ExchangeRateToIRR = input.ExchangeRateToIRR,
                UnitPriceIRR = line.UnitPriceIRR,
                RecyclableWasteQuantity = input.RecyclableWasteQuantity,
                RecyclableWasteUnitPriceIRR = line.RecyclableWasteUnitPriceIRR,
                RecyclableWasteValueIRR = line.RecyclableWasteValueIRR,
                MaterialConsumptionCostIRR = line.MaterialConsumptionCostIRR,
                NetComponentCostIRR = line.NetComponentCostIRR,
                ConsumptionCoefficient = input.ConsumptionCoefficient,
                TotalCostPerProductIRR = line.TotalCostPerProductIRR
            });
        }

        db.ProductCostings.Add(costing);
        await db.SaveChangesAsync();
        await audit.WriteAsync("ثبت نهایی آنالیز بهای تمام‌شده", nameof(ProductCosting), costing.Id.ToString(), $"محصول: {product.Name}، نسخه: {version}، بهای کل: {costing.TotalCostPerProductIRR:N4} ریال");
        HttpContext.Session.ClearWizard();
        TempData["Success"] = $"آنالیز بهای تمام‌شده محصول با نسخه {version} با موفقیت ثبت شد.";
        return RedirectToAction("Details", "Costings", new { id = costing.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Cancel()
    {
        HttpContext.Session.ClearWizard();
        return RedirectToAction("Index", "Home");
    }

    private async Task PopulateLookupsAsync(CostingItemsViewModel model)
    {
        model.MaterialTypes = await db.MaterialTypes.Where(x => x.IsActive).OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
        model.Units = await db.Units.Where(x => x.IsActive).OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
        model.SupplySources = await db.SupplySources.Where(x => x.IsActive).OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
        var currencies = await db.Currencies.Where(x => x.IsActive).OrderBy(x => x.Code).ToListAsync();
        model.Currencies = currencies.Select(x => new SelectListItem($"{x.Code} - {x.Name}", x.Id.ToString())).ToList();
        model.CurrencyRates = currencies.ToDictionary(
            x => x.Id,
            x => CurrencyRules.IsIranianRial(x) ? 1m : x.DefaultRateToIRR);
        model.RialCurrencyIds = currencies
            .Where(CurrencyRules.IsIranianRial)
            .Select(x => x.Id)
            .ToList();
    }

    private async Task<CostingPreviewViewModel> BuildPreviewAsync(Product product, List<CostingItemInputModel> items)
    {
        var materialTypes = await db.MaterialTypes.ToDictionaryAsync(x => x.Id, x => x.Name);
        var units = await db.Units.ToDictionaryAsync(x => x.Id, x => x.Name);
        var sources = await db.SupplySources.ToDictionaryAsync(x => x.Id, x => x.Name);
        var currencies = await db.Currencies.ToDictionaryAsync(x => x.Id, x => x.Code);
        var preview = new CostingPreviewViewModel { ProductId = product.Id, ProductName = product.Name };
        foreach (var item in items)
        {
            var line = calculator.Calculate(item);
            line.MaterialTypeName = materialTypes.GetValueOrDefault(item.MaterialTypeId, "-");
            line.UnitName = units.GetValueOrDefault(item.UnitOfMeasureId, "-");
            line.SupplySourceName = sources.GetValueOrDefault(item.SupplySourceId, "-");
            line.CurrencyCode = currencies.GetValueOrDefault(item.CurrencyId, "-");
            preview.Lines.Add(line);
        }
        return preview;
    }
}
