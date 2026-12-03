using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace BakeMan.Web.Controllers;

public class AccountController : Controller
{
    private const string DemoUser = "admin";
    private const string DemoPassword = "Admin123!";

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true) return Redirect("/Ingredients");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string? username, string? password)
    {
        if (username == DemoUser && password == DemoPassword)
        {
            var identity = new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Name, DemoUser) },
                CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
            return Redirect("/Ingredients");
        }
        ViewBag.Error = "Usuario o contraseña incorrectos";
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return Redirect("/Account/Login");
    }
}
