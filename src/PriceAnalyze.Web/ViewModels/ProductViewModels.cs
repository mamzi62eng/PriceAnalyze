using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PriceAnalyze.Web.ViewModels;

public sealed class ProductEditViewModel
{
    public int Id { get; set; }
    [Required(ErrorMessage = "کد محصول الزامی است."), StringLength(40)] public string Code { get; set; } = "";
    [Required(ErrorMessage = "نام محصول الزامی است."), StringLength(200)] public string Name { get; set; } = "";
    [StringLength(100)] public string? Model { get; set; }
    [StringLength(1000)] public string? Description { get; set; }
    public int? BaseUnitId { get; set; }
    public bool IsActive { get; set; } = true;
    public List<SelectListItem> Units { get; set; } = new();
}
