using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers;

public class AccountController : Controller
{
    private readonly IConfiguration _configuration;

    public AccountController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [AllowAnonymous]
    public IActionResult Login() => View(new LoginModel());

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var adminName = _configuration["Admin:UserName"];
        var adminPassword = _configuration["Admin:Password"];

        if (string.IsNullOrWhiteSpace(adminName) || string.IsNullOrWhiteSpace(adminPassword))
        {
            ModelState.AddModelError(string.Empty, "Yönetici hesabını yapılandırın.");
            return View(model);
        }

        var expected = SHA256.HashData(Encoding.UTF8.GetBytes(adminPassword));
        var supplied = SHA256.HashData(Encoding.UTF8.GetBytes(model.Password));
        if (!CryptographicOperations.FixedTimeEquals(expected, supplied) || model.UserName != adminName)
        {
            ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
            return View(model);
        }

        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, adminName) },
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToAction("Index", "Listing");
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
}
