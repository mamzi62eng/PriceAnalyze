using PriceAnalyze.Web.Data;
using PriceAnalyze.Web.Models;

namespace PriceAnalyze.Web.Services;

public sealed class AuditLogService(PriceAnalyzeDbContext db, IHttpContextAccessor httpContextAccessor)
{
    public async Task WriteAsync(string action, string? entityName = null, string? entityId = null, string? details = null)
    {
        var context = httpContextAccessor.HttpContext;
        var userName = context?.User?.Identity?.IsAuthenticated == true
            ? context.User.Identity!.Name ?? "کاربر سامانه"
            : "کاربر ناشناس";
        db.AuditLogs.Add(new AuditLog
        {
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details,
            UserName = userName,
            IpAddress = context?.Connection.RemoteIpAddress?.ToString(),
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
    }
}
