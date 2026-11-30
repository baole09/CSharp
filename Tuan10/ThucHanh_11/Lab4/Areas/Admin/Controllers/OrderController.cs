using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreLab.Data;
namespace StoreLab.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="Admin")]
public class OrderController : Controller
{
    private readonly ApplicationDbContext _db;
    public OrderController(ApplicationDbContext db)=>_db=db;
    public async Task<IActionResult> Index()=>View(await _db.Orders.AsNoTracking().Include(o=>o.User).OrderByDescending(o=>o.OrderDate).ToListAsync());
    public async Task<IActionResult> Display(int id)
    {
        var order=await _db.Orders.AsNoTracking().Include(o=>o.User).Include(o=>o.OrderDetails).FirstOrDefaultAsync(o=>o.Id==id);
        return order is null ? NotFound() : View(order);
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id,string status)
    {
        if(status is not ("Mới" or "Đang xử lý" or "Đã giao" or "Đã hủy"))return BadRequest();
        var order=await _db.Orders.FindAsync(id);if(order is null)return NotFound();
        order.Status=status;await _db.SaveChangesAsync();return RedirectToAction(nameof(Display),new {id});
    }
}
