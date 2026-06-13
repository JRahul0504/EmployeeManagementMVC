using EmployeeManagementMVC.Models;
using EmployeeManagementMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementMVC.Controllers;

public class DepartmentController : Controller
{
    private readonly IDepartmentService _departmentService;

    public DepartmentController(
        IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    public async Task<IActionResult> Index()
    {
        var departments =
            await _departmentService.GetAllAsync();

        return View(departments);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        DepartmentDto dto)
    {
        await _departmentService.CreateAsync(dto);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var department =
            await _departmentService.GetByIdAsync(id);

        return View(department);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(
        int id,
        DepartmentDto dto)
    {
        await _departmentService.UpdateAsync(
            id,
            dto);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var department =
            await _departmentService.GetByIdAsync(id);

        return View(department);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _departmentService.DeleteAsync(id);

        return RedirectToAction(nameof(Index));
    }
}