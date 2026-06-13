using EmployeeManagementMVC.Models;
using EmployeeManagementMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementMVC.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result =
            await _authService.LoginAsync(dto);

        if (result == null)
        {
            ViewBag.Error =
                "Invalid Username or Password";

            return View();
        }

        HttpContext.Session.SetString(
            "JWToken",
            result.Token);

        HttpContext.Session.SetString(
            "Role",
            result.Role);

        HttpContext.Session.SetString(
            "Username",
            result.Username);

        return RedirectToAction(
            "Index",
            "Employee");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        try
        {
            var result = await _authService.RegisterAsync(dto);

            TempData["Success"] =
                "Registration completed successfully.";

            return RedirectToAction("Login");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;

            return View(dto);
        }
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();

        return RedirectToAction(nameof(Login));
    }
}