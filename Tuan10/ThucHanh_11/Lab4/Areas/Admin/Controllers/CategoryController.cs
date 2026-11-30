using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreLab.Models;
using StoreLab.Repositories;
namespace StoreLab.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="Admin")]
public class CategoryController : Controller
{
    private readonly ICategoryRepository _categories;
    public CategoryController(ICategoryRepository categories)=>_categories=categories;
    public async Task<IActionResult> Index()=>View(await _categories.GetAllAsync());
    [HttpGet] public IActionResult Add()=>View("Form",new Category());
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Category category)
    {
        if(!ModelState.IsValid)return View("Form",category);
        try { await _categories.AddAsync(new Category { Name=category.Name.Trim() });return RedirectToAction(nameof(Index)); }
        catch(DbUpdateException){ModelState.AddModelError("","Danh mục đã tồn tại hoặc không thể lưu.");return View("Form",category);}
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    { var c=await _categories.GetByIdAsync(id);return c is null ? NotFound() : View("Form",c); }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,Category category)
    {
        if(id!=category.Id)return BadRequest();
        if(!ModelState.IsValid)return View("Form",category);
        try { if (!await _categories.UpdateAsync(new Category{Id=id,Name=category.Name.Trim()}))return NotFound();return RedirectToAction(nameof(Index)); }
        catch(DbUpdateException){ModelState.AddModelError("","Danh mục đã tồn tại hoặc không thể lưu.");return View("Form",category);}
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if(await _categories.GetByIdAsync(id) is null)return NotFound();
        if(!await _categories.DeleteAsync(id))TempData["Error"]="Không thể xóa danh mục đang có sản phẩm.";
        return RedirectToAction(nameof(Index));
    }
}
