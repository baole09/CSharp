using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreLab.Models;
using StoreLab.Repositories;
using StoreLab.ViewModels;
namespace StoreLab.Controllers;

[ApiController]
[Route("api/products")]
public class ProductApiController : ControllerBase
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly StoreLab.Data.ImageStorage _images;
    public ProductApiController(IProductRepository products,ICategoryRepository categories,StoreLab.Data.ImageStorage images)
    { _products=products;_categories=categories;_images=images; }
    private static object Output(Product p)=>new
    {
        p.Id,p.Name,p.Price,p.Description,p.CategoryId,CategoryName=p.Category?.Name,
        p.ImageUrl,ImageUrls=p.Images.Select(i=>i.Url).ToList()
    };
    [HttpGet]
    public async Task<IActionResult> GetProducts()
    { var products=await _products.GetAllAsync();return Ok(products.Select(Output).ToList()); }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductById(int id)
    { var p=await _products.GetByIdAsync(id);return p is null ? NotFound() : Ok(Output(p)); }
    [HttpPost,Authorize(Roles="Admin"),ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProduct(ApiProductInput input)
    {
        if(await _categories.GetByIdAsync(input.CategoryId) is null)return BadRequest(new {message="Danh mục không tồn tại."});
        var p=await _products.AddAsync(new Product { Name=input.Name.Trim(),Price=input.Price,Description=input.Description?.Trim() ?? "",CategoryId=input.CategoryId });
        return CreatedAtAction(nameof(GetProductById),new {id=p.Id},Output(p));
    }
    [HttpPut("{id:int}"),Authorize(Roles="Admin"),ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProduct(int id,ApiProductInput input)
    {
        if(id!=input.Id)return BadRequest(new {message="ID trong đường dẫn và nội dung phải trùng nhau."});
        var old=await _products.GetByIdAsync(id);
        if(old is null)return NotFound();
        if(await _categories.GetByIdAsync(input.CategoryId) is null)return BadRequest(new {message="Danh mục không tồn tại."});
        await _products.UpdateAsync(new Product { Id=id,Name=input.Name.Trim(),Price=input.Price,Description=input.Description?.Trim() ?? "",CategoryId=input.CategoryId,ImageUrl=old.ImageUrl });
        return NoContent();
    }
    [HttpDelete("{id:int}"),Authorize(Roles="Admin"),ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var p=await _products.GetByIdAsync(id);if(p is null)return NotFound();
        if(!await _products.DeleteAsync(id))return NotFound();
        _images.Delete(p.ImageUrl);foreach(var img in p.Images)_images.Delete(img.Url);
        return NoContent();
    }
}
