using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StoreLab.Models;
using StoreLab.ViewModels;
namespace StoreLab.Controllers;
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;
    public AccountController(UserManager<ApplicationUser> users,SignInManager<ApplicationUser> signIn)
    { _users=users; _signIn=signIn; }
    [HttpGet,AllowAnonymous]
    public IActionResult Register()=>View(new RegisterViewModel());
    [HttpPost,AllowAnonymous,ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user=new ApplicationUser { UserName=model.Email.Trim(),Email=model.Email.Trim(),FirstName=model.FirstName.Trim(),LastName=model.LastName.Trim(),Address=model.Address?.Trim(),Age=model.Age };
        var result=await _users.CreateAsync(user,model.Password);
        if (!result.Succeeded) { foreach(var error in result.Errors) ModelState.AddModelError("",error.Description);return View(model); }
        await _users.AddToRoleAsync(user,"Customer");
        await _signIn.SignInAsync(user,isPersistent:false);
        return RedirectToAction("Index","Product")!;
    }
    [HttpGet,AllowAnonymous]
    public IActionResult Login(string? returnUrl=null)
    { ViewBag.ReturnUrl=Url.IsLocalUrl(returnUrl) ? returnUrl : null;return View(new LoginViewModel()); }
    [HttpPost,AllowAnonymous,ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model,string? returnUrl=null)
    {
        ViewBag.ReturnUrl=Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        if (!ModelState.IsValid) return View(model);
        var result=await _signIn.PasswordSignInAsync(model.Email.Trim(),model.Password,model.RememberMe,lockoutOnFailure:false);
        if (!result.Succeeded) { ModelState.AddModelError("","Email hoặc mật khẩu không đúng.");return View(model); }
        if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl!);
        return RedirectToAction("Index","Product")!;
    }
    [HttpPost,Authorize,ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    { await _signIn.SignOutAsync();return RedirectToAction("Index","Product")!; }
    public IActionResult AccessDenied()=>View();
}
