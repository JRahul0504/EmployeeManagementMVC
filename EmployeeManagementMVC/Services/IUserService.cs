using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Services;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();

    Task<UserDto?> GetByIdAsync(int id);

    Task<bool> DeleteAsync(int id);
}