using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreLab.Repositories;
namespace StoreLab.Controllers;
public class ApiProductsController : Controller
{
    private readonly ICategoryRepository _categories;
    public ApiProductsController(ICategoryRepository categories)=>_categories=categories;
    public IActionResult Index()=>View();
    public IActionResult Display(int id){if(id<=0)return NotFound();ViewBag.Id=id;return View();}
    [Authorize(Roles="Admin")]
    public async Task<IActionResult> Create()
    { ViewBag.Categories=await _categories.GetAllAsync();return View(); }
    [Authorize(Roles="Admin")]
    public async Task<IActionResult> Edit(int id)
    { if(id<=0)return NotFound();ViewBag.Id=id;ViewBag.Categories=await _categories.GetAllAsync();return View(); }
    [Authorize(Roles="Admin")]
    public IActionResult Delete(int id)
    { if(id<=0)return NotFound();ViewBag.Id=id;return View(); }
}
