using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginDto dto);

    Task<LoginResponseDto?> RegisterAsync(RegisterDto dto);
}