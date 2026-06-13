namespace EmployeeManagementMVC.Models;

public class EmployeeCreateDto
{
    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string Phone { get; set; } = "";

    public decimal Salary { get; set; }

    public int DepartmentId { get; set; }

    public string Status { get; set; } = "";

    public List<DepartmentDto> Departments { get; set; }
        = new();
}