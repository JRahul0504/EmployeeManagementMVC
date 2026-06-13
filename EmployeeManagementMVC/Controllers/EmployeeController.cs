using EmployeeManagementMVC.Models;
using EmployeeManagementMVC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementMVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(
            IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        // GET: Employee

        public async Task<IActionResult> Index(
    string searchTerm,
    string department,
    string status)
        {
            var employees =
                await _employeeService.GetAllAsync();

            // Search

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                employees = employees
                    .Where(e =>
                        e.Name.Contains(
                            searchTerm,
                            StringComparison.OrdinalIgnoreCase)

                        ||

                        e.Email.Contains(
                            searchTerm,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Department Filter

            if (!string.IsNullOrWhiteSpace(department)
                && department != "All")
            {
                employees = employees
                    .Where(e =>
                        e.DepartmentName == department)
                    .ToList();
            }

            // Status Filter

            if (!string.IsNullOrWhiteSpace(status)
                && status != "All")
            {
                employees = employees
                    .Where(e =>
                        e.Status == status)
                    .ToList();
            }

            ViewBag.SearchTerm = searchTerm;
            ViewBag.Department = department;
            ViewBag.Status = status;

            return View(employees);
        }
        //public async Task<IActionResult> Index()
        //{
        //    var employees =
        //        await _employeeService.GetAllAsync();

        //    return View(employees);
        //}

        // GET: Employee/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var employee =
                await _employeeService.GetByIdAsync(id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // GET: Employee/Create
        public IActionResult Create()
        {
            if (!IsAdmin())
                return View("~/Views/Shared/AccessDenied.cshtml");

            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            EmployeeCreateDto dto)
        {
            if (!IsAdmin())
                return View("~/Views/Shared/AccessDenied.cshtml");

            if (!ModelState.IsValid)
                return View(dto);

            await _employeeService.CreateAsync(dto);

            TempData["Success"] =
                "Employee created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Employee/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin())
                return View("~/Views/Shared/AccessDenied.cshtml");

            var employee =
                await _employeeService.GetByIdAsync(id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            EmployeeDto dto)
        {
            if (!IsAdmin())
                return View("~/Views/Shared/AccessDenied.cshtml");

            if (!ModelState.IsValid)
                return View(dto);

            var updateDto =
                new EmployeeUpdateDto
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Salary = dto.Salary,
                    DepartmentId = dto.DepartmentId,
                    ProfileImage = dto.ProfileImage,
                    Status = dto.Status
                };

            await _employeeService.UpdateAsync(
                id,
                updateDto);

            TempData["Success"] =
                "Employee updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Employee/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin())
                return View("~/Views/Shared/AccessDenied.cshtml");

            var employee =
                await _employeeService.GetByIdAsync(id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // POST: Employee/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(EmployeeDto dto)
        {
            if (!IsAdmin())
                return View("~/Views/Shared/AccessDenied.cshtml");

            await _employeeService.DeleteAsync(dto.Id);

            TempData["Success"] =
                "Employee deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}