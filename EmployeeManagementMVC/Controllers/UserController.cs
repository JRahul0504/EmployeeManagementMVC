using EmployeeManagementMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementMVC.Controllers;

public class UserController : Controller
{
    private readonly IUserService _userService;

    public UserController(
        IUserService userService)
    {
        _userService = userService;
    }

    private bool IsAdmin()
    {
        return HttpContext.Session
            .GetString("Role") == "Admin";
    }

    public async Task<IActionResult> Index()
    {
        if (!IsAdmin())
            return RedirectToAction(
                "Index",
                "Employee");

        var users =
            await _userService.GetAllAsync();

        return View(users);
    }

    public async Task<IActionResult> Details(int id)
    {
        if (!IsAdmin())
            return RedirectToAction(
                "Index",
                "Employee");

        var user =
            await _userService.GetByIdAsync(id);

        if (user == null)
            return NotFound();

        return View(user);
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (!IsAdmin())
            return RedirectToAction(
                "Index",
                "Employee");

        var user =
            await _userService.GetByIdAsync(id);

        if (user == null)
            return NotFound();

        return View(user);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!IsAdmin())
            return RedirectToAction(
                "Index",
                "Employee");

        await _userService.DeleteAsync(id);

        return RedirectToAction(nameof(Index));
    }
}