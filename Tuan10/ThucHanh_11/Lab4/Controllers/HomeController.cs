using Microsoft.AspNetCore.Mvc;
namespace StoreLab.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index","Product")!;
    public IActionResult Contact() => View();
    public IActionResult Error() => View();
}
