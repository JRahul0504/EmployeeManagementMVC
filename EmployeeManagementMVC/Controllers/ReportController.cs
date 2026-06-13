using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementMVC.Controllers
{
    public class ReportController : Controller
    {
        public IActionResult DepartmentDistribution()
        {
            return View();
        }
    }
}