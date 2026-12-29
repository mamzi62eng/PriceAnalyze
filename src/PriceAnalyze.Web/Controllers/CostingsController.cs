using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PriceAnalyze.Web.Data;

namespace PriceAnalyze.Web.Controllers;

public sealed class CostingsController(PriceAnalyzeDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var rows = await db.ProductCostings.Include(x => x.Product).OrderByDescending(x => x.CreatedAtUtc).ToListAsync();
        return View(rows);
    }

    public async Task<IActionResult> Details(long id)
    {
        var costing = await db.ProductCostings.Include(x => x.Product).ThenInclude(x => x.BaseUnit)
            .Include(x => x.Items).ThenInclude(x => x.MaterialType)
            .Include(x => x.Items).ThenInclude(x => x.Unit)
            .Include(x => x.Items).ThenInclude(x => x.SupplySource)
            .Include(x => x.Items).ThenInclude(x => x.Currency)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (costing is null) return NotFound();
        return View(costing);
    }
}
