namespace EmployeeManagementMVC.Models;

public class EmployeeUpdateDto
{
    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string Phone { get; set; } = "";

    public decimal Salary { get; set; }

    public int DepartmentId { get; set; }

    public string? ProfileImage { get; set; }

    public string? Status { get; set; }
}