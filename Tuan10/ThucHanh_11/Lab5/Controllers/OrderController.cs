using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreLab.Data;
namespace StoreLab.Controllers;
[Authorize]
public class OrderController : Controller
{
    private readonly ApplicationDbContext _db;
    public OrderController(ApplicationDbContext db)=>_db=db;
    public async Task<IActionResult> Index()
    {
        var id=User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return View(await _db.Orders.AsNoTracking().Where(o=>o.UserId==id).OrderByDescending(o=>o.OrderDate).ToListAsync());
    }
    public async Task<IActionResult> Display(int id)
    {
        var userId=User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var order=await _db.Orders.AsNoTracking().Include(o=>o.OrderDetails).FirstOrDefaultAsync(o=>o.Id==id && o.UserId==userId);
        return order is null ? NotFound() : View(order);
    }
}
