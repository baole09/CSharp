using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreLab.Data;
using StoreLab.Helpers;
using StoreLab.Models;
using StoreLab.Repositories;
using StoreLab.ViewModels;
namespace StoreLab.Controllers;
public class ShoppingCartController : Controller
{
    private readonly IProductRepository _products;
    private readonly ApplicationDbContext _db;
    public ShoppingCartController(IProductRepository products,ApplicationDbContext db)
    { _products=products;_db=db; }
    private ShoppingCart Cart()=>HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart") ?? new ShoppingCart();
    private void Save(ShoppingCart cart)=>HttpContext.Session.SetObjectAsJson("Cart",cart);
    public IActionResult Index()=>View(Cart());
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int productId,int quantity=1)
    {
        if(quantity is < 1 or > 100)return BadRequest("Số lượng phải từ 1 đến 100.");
        var p=await _products.GetByIdAsync(productId);
        if(p is null)return NotFound();
        var cart=Cart();
        try { cart.AddItem(new CartItem { ProductId=p.Id,Name=p.Name,Price=p.Price,ImageUrl=p.ImageUrl,Quantity=quantity }); }
        catch(ArgumentOutOfRangeException){TempData["CartError"]="Tối đa 100 sản phẩm cho mỗi mặt hàng.";return RedirectToAction(nameof(Index));}
        Save(cart);TempData["CartSuccess"]="Đã thêm vào giỏ hàng.";return RedirectToAction(nameof(Index));
    }
    [HttpPost,ValidateAntiForgeryToken]
    public IActionResult UpdateQuantity(int productId,int quantity)
    {
        if(quantity>100)return BadRequest("Tối đa 100 sản phẩm.");
        var cart=Cart();cart.UpdateQuantity(productId,quantity);Save(cart);return RedirectToAction(nameof(Index));
    }
    [HttpPost,ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(int productId)
    { var cart=Cart();cart.RemoveItem(productId);Save(cart);return RedirectToAction(nameof(Index)); }

    [Authorize,HttpGet]
    public IActionResult Checkout()
    { if(!Cart().Items.Any())return RedirectToAction(nameof(Index));return View(new CheckoutViewModel()); }
    [Authorize,HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel form)
    {
        var cart=Cart();
        if(!cart.Items.Any())return RedirectToAction(nameof(Index));
        if(!ModelState.IsValid)return View(form);
        // Lấy lại giá hiện hành từ DB. Không tin giá và tên lưu trong cookie/session.
        var ids=cart.Items.Select(i=>i.ProductId).ToList();
        var products=await _db.Products.AsNoTracking().Where(p=>ids.Contains(p.Id)).ToDictionaryAsync(p=>p.Id);
        if(products.Count!=ids.Count)
        {ModelState.AddModelError("","Một sản phẩm không còn bán; vui lòng xóa sản phẩm đó khỏi giỏ.");return View(form);}
        var userId=User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if(userId is null)return Challenge();
        var order=new Order
        {
            UserId=userId,OrderDate=DateTime.UtcNow,ShippingAddress=form.ShippingAddress.Trim(),Notes=form.Notes?.Trim(),Status="Mới",
            OrderDetails=cart.Items.Select(item=>new OrderDetail
            {
                ProductId=item.ProductId,ProductName=products[item.ProductId].Name,
                Price=products[item.ProductId].Price,Quantity=item.Quantity
            }).ToList()
        };
        order.TotalPrice=order.OrderDetails.Sum(x=>x.Price*x.Quantity);
        _db.Orders.Add(order);await _db.SaveChangesAsync();
        HttpContext.Session.Remove("Cart");
        return RedirectToAction(nameof(OrderCompleted),new {id=order.Id});
    }
    [Authorize,HttpGet]
    public async Task<IActionResult> OrderCompleted(int id)
    {
        var userId=User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var order=await _db.Orders.AsNoTracking().FirstOrDefaultAsync(o=>o.Id==id && o.UserId==userId);
        return order is null ? NotFound() : View(order);
    }
}
