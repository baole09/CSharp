using Microsoft.AspNetCore.Mvc;
using StoreLab.Repositories;
namespace StoreLab.Controllers;
public class CategoryController : Controller
{
    private readonly ICategoryRepository _categories;
    public CategoryController(ICategoryRepository categories)=>_categories=categories;
    public async Task<IActionResult> Index()=>View(await _categories.GetAllAsync());
}
