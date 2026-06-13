using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
    {
        var response =
            await _httpClient.PostAsJsonAsync(
                "api/auth/login",
                dto);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content
            .ReadFromJsonAsync<LoginResponseDto>();
    }

    public async Task<LoginResponseDto?> RegisterAsync(RegisterDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/auth/register",
            dto);

        if (!response.IsSuccessStatusCode)
        {
            var errorMessage = await response.Content.ReadAsStringAsync();
            throw new Exception(errorMessage);
        }

        return await response.Content
            .ReadFromJsonAsync<LoginResponseDto>();
    }
}