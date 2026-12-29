using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PriceAnalyze.Web.Data;

namespace PriceAnalyze.Web.Controllers;

public sealed class AuditLogsController(PriceAnalyzeDbContext db) : Controller
{
    public async Task<IActionResult> Index(int page = 1)
    {
        const int pageSize = 30;
        page = Math.Max(page, 1);
        var query = db.AuditLogs.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc);
        var total = await query.CountAsync();
        ViewBag.Page = page; ViewBag.TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        return View(await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync());
    }
}
