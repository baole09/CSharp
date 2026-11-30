using Microsoft.EntityFrameworkCore;
using StoreLab.Data;
using StoreLab.Models;
namespace StoreLab.Repositories;
public class EFProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _db;
    public EFProductRepository(ApplicationDbContext db) => _db = db;
    public Task<List<Product>> GetAllAsync() => _db.Products.AsNoTracking().Include(p => p.Category).OrderBy(p => p.Id).ToListAsync();
    public Task<Product?> GetByIdAsync(int id) => _db.Products.AsNoTracking().Include(p => p.Category).Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);
    public async Task<Product> AddAsync(Product product) { _db.Products.Add(product); await _db.SaveChangesAsync(); return product; }
    public async Task<bool> UpdateAsync(Product product)
    {
        var current = await _db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == product.Id);
        if (current is null) return false;
        current.Name = product.Name; current.Price = product.Price; current.Description = product.Description;
        current.CategoryId = product.CategoryId; current.ImageUrl = product.ImageUrl;
        foreach (var image in product.Images) current.Images.Add(new ProductImage { Url = image.Url });
        await _db.SaveChangesAsync(); return true;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var current = await _db.Products.FindAsync(id);
        if (current is null) return false;
        _db.Products.Remove(current); await _db.SaveChangesAsync(); return true;
    }
}
