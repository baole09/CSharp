using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StoreLab.Data;
using StoreLab.Models;
using StoreLab.Repositories;
using StoreLab.ViewModels;
namespace StoreLab.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="Admin")]
public class ProductController : Controller
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly ImageStorage _images;
    public ProductController(IProductRepository products,ICategoryRepository categories,ImageStorage images)
    { _products=products;_categories=categories;_images=images; }
    public async Task<IActionResult> Index()=>View(await _products.GetAllAsync());
    [HttpGet]
    public async Task<IActionResult> Add()
    { await Categories();return View(new ProductFormViewModel()); }
    [HttpPost,ValidateAntiForgeryToken,RequestSizeLimit(40*1024*1024)]
    public async Task<IActionResult> Add(ProductFormViewModel form)
    {
        await ValidateCategory(form.CategoryId);
        if ((form.MoreImages?.Count ?? 0)>6) ModelState.AddModelError(nameof(form.MoreImages),"Tối đa 6 ảnh phụ.");
        if (!ModelState.IsValid) { await Categories();return View(form); }
        var saved=new List<string>();
        try
        {
            string? hero=form.Image is null ? null : await Store(form.Image,saved);
            var images=new List<ProductImage>();
            foreach(var f in form.MoreImages ?? new()) images.Add(new ProductImage { Url=await Store(f,saved) });
            await _products.AddAsync(new Product { Name=form.Name.Trim(),Price=form.Price,Description=form.Description?.Trim() ?? "",CategoryId=form.CategoryId,ImageUrl=hero,Images=images });
            TempData["Success"]="Đã thêm sản phẩm.";return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or DbUpdateException)
        { Cleanup(saved);ModelState.AddModelError("",ex is DbUpdateException ? "Không thể lưu sản phẩm vào cơ sở dữ liệu." : ex.Message); }
        await Categories();return View(form);
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var p=await _products.GetByIdAsync(id);if(p is null)return NotFound();
        await Categories();return View(ToForm(p));
    }
    [HttpPost,ValidateAntiForgeryToken,RequestSizeLimit(40*1024*1024)]
    public async Task<IActionResult> Edit(int id,ProductFormViewModel form)
    {
        if (id!=form.Id) return BadRequest();
        var old=await _products.GetByIdAsync(id);if(old is null)return NotFound();
        await ValidateCategory(form.CategoryId);
        if(old.Images.Count+(form.MoreImages?.Count ?? 0)>6) ModelState.AddModelError(nameof(form.MoreImages),"Tối đa 6 ảnh phụ.");
        if (!ModelState.IsValid) { await Categories();Restore(form,old);return View(form); }
        var saved=new List<string>();
        try
        {
            string? hero=form.Image is null ? null : await Store(form.Image,saved);
            var images=new List<ProductImage>();
            foreach(var f in form.MoreImages ?? new()) images.Add(new ProductImage { Url=await Store(f,saved) });
            bool ok=await _products.UpdateAsync(new Product { Id=id,Name=form.Name.Trim(),Price=form.Price,Description=form.Description?.Trim() ?? "",CategoryId=form.CategoryId,ImageUrl=hero ?? old.ImageUrl,Images=images });
            if(!ok) { Cleanup(saved);return NotFound(); }
            if(hero is not null) _images.Delete(old.ImageUrl);
            TempData["Success"]="Đã sửa sản phẩm.";return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or DbUpdateException)
        { Cleanup(saved);ModelState.AddModelError("",ex is DbUpdateException ? "Không thể lưu thay đổi." : ex.Message); }
        await Categories();Restore(form,old);return View(form);
    }
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    { var p=await _products.GetByIdAsync(id);return p is null ? NotFound() : View(p); }
    [HttpPost,ActionName("Delete"),ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var p=await _products.GetByIdAsync(id);if(p is null)return NotFound();
        if (!await _products.DeleteAsync(id)) return NotFound();
        _images.Delete(p.ImageUrl);foreach(var image in p.Images)_images.Delete(image.Url);
        TempData["Success"]="Đã xóa sản phẩm.";return RedirectToAction(nameof(Index));
    }
    private async Task Categories()=>ViewBag.Categories=new SelectList(await _categories.GetAllAsync(),"Id","Name");
    private async Task ValidateCategory(int id)
    { if (await _categories.GetByIdAsync(id) is null) ModelState.AddModelError("CategoryId","Danh mục không hợp lệ."); }
    private static ProductFormViewModel ToForm(Product p)=>new() { Id=p.Id,Name=p.Name,Price=p.Price,Description=p.Description,CategoryId=p.CategoryId,CurrentImage=p.ImageUrl,CurrentImages=p.Images.Select(i=>i.Url).ToList() };
    private static void Restore(ProductFormViewModel form,Product p)
    { form.CurrentImage=p.ImageUrl;form.CurrentImages=p.Images.Select(i=>i.Url).ToList(); }
    private async Task<string> Store(IFormFile f,List<string> saved)
    { var url=await _images.SaveAsync(f);saved.Add(url);return url; }
    private void Cleanup(IEnumerable<string> saved)
    { foreach(var url in saved)_images.Delete(url); }
}
