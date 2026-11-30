using Microsoft.AspNetCore.Mvc;
using StoreLab.Repositories;
namespace StoreLab.Controllers;
public class ProductController : Controller
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    public ProductController(IProductRepository products, ICategoryRepository categories)
    { _products=products; _categories=categories; }
    public async Task<IActionResult> Index(string? search,int? categoryId)
    {
        var products=await _products.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(search)) products=products.Where(p=>p.Name.Contains(search.Trim(),StringComparison.OrdinalIgnoreCase)).ToList();
        if (categoryId is > 0) products=products.Where(p=>p.CategoryId==categoryId).ToList();
        ViewBag.Categories=await _categories.GetAllAsync();
        ViewBag.Search=search; ViewBag.CategoryId=categoryId;
        return View(products);
    }
    public async Task<IActionResult> Display(int id)
    {
        var p=await _products.GetByIdAsync(id);
        return p is null ? NotFound() : View(p);
    }
}
