using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Services;

public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();

    Task<DepartmentDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(DepartmentDto dto);

    Task<bool> UpdateAsync(int id, DepartmentDto dto);

    Task<bool> DeleteAsync(int id);
}