using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PriceAnalyze.Web.Data;

namespace PriceAnalyze.Web.Controllers;

public sealed class HomeController(PriceAnalyzeDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await db.Products.CountAsync(x => x.IsActive);
        ViewBag.CostingCount = await db.ProductCostings.CountAsync();
        ViewBag.MaterialCount = await db.MaterialTypes.CountAsync(x => x.IsActive);
        ViewBag.RecentCostings = await db.ProductCostings
            .Include(x => x.Product)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(6)
            .ToListAsync();
        return View();
    }

    public IActionResult Error() => View();
}
