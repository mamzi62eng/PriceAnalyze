using System.Text.Json;
using PriceAnalyze.Web.ViewModels;

namespace PriceAnalyze.Web.Services;

public static class WizardSessionExtensions
{
    private const string SessionKey = "PriceAnalyze.CostingWizard";
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static void SetWizard(this ISession session, CostingWizardState state) =>
        session.SetString(SessionKey, JsonSerializer.Serialize(state, Options));

    public static CostingWizardState? GetWizard(this ISession session)
    {
        var value = session.GetString(SessionKey);
        return string.IsNullOrWhiteSpace(value) ? null : JsonSerializer.Deserialize<CostingWizardState>(value, Options);
    }

    public static void ClearWizard(this ISession session) => session.Remove(SessionKey);
}

public sealed class CostingWizardState
{
    public int ProductId { get; set; }
    public List<CostingItemInputModel> Items { get; set; } = new();
}
