using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace StoreLab.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="Admin")]
public class AdminController : Controller
{
    public IActionResult Index()=>View();
}
