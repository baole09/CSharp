using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreLab.Models;
namespace StoreLab.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="Admin")]
public class UserController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    public UserController(UserManager<ApplicationUser> users)=>_users=users;
    public async Task<IActionResult> Index()=>View(await _users.Users.OrderBy(u=>u.Email).ToListAsync());
}
