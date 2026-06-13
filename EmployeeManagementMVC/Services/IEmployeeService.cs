using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Services;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync();

    Task<EmployeeDto?> GetByIdAsync(int id);

    Task<bool> CreateAsync(EmployeeCreateDto dto);

    Task<bool> UpdateAsync(int id, EmployeeUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}