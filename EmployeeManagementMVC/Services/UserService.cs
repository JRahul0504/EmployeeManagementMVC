using System.Net.Http.Headers;
using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Services;

public class UserService : IUserService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    private void AddToken()
    {
        var token =
            _httpContextAccessor.HttpContext?
            .Session
            .GetString("JWToken");

        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token);
        }
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        AddToken();

        var response =
            await _httpClient.GetAsync("api/users");

        if (!response.IsSuccessStatusCode)
            return new List<UserDto>();

        return await response.Content
            .ReadFromJsonAsync<List<UserDto>>()
            ?? new List<UserDto>();
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        AddToken();

        var response =
            await _httpClient.GetAsync(
                $"api/users/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content
            .ReadFromJsonAsync<UserDto>();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        AddToken();

        var response =
            await _httpClient.DeleteAsync(
                $"api/users/{id}");

        return response.IsSuccessStatusCode;
    }
}