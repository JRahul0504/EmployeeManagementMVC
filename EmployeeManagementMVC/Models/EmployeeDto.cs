namespace EmployeeManagementMVC.Models;

public class EmployeeDto
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string Phone { get; set; } = "";

    public decimal Salary { get; set; }

    public int DepartmentId { get; set; }

    public string DepartmentName { get; set; } = "";

    public string? ProfileImage { get; set; }

    public string? Status { get; set; }

    public DateTime CreatedDate { get; set; }
}