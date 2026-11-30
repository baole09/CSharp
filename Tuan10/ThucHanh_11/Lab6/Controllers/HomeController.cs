using Microsoft.AspNetCore.Mvc;
namespace StoreLab.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index","ApiProducts")!;
    public IActionResult Contact() => View();
    public IActionResult Error() => View();
}
