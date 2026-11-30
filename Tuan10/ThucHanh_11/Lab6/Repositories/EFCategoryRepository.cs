using Microsoft.EntityFrameworkCore;
using StoreLab.Data;
using StoreLab.Models;
namespace StoreLab.Repositories;
public class EFCategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _db;
    public EFCategoryRepository(ApplicationDbContext db) => _db = db;
    public Task<List<Category>> GetAllAsync() => _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    public Task<Category?> GetByIdAsync(int id) => _db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    public async Task<Category> AddAsync(Category category) { _db.Categories.Add(category); await _db.SaveChangesAsync(); return category; }
    public async Task<bool> UpdateAsync(Category category)
    {
        var current = await _db.Categories.FindAsync(category.Id);
        if (current is null) return false;
        current.Name = category.Name; await _db.SaveChangesAsync(); return true;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var current = await _db.Categories.FindAsync(id);
        if (current is null) return false;
        if (await _db.Products.AnyAsync(p => p.CategoryId == id)) return false;
        _db.Categories.Remove(current); await _db.SaveChangesAsync(); return true;
    }
}
