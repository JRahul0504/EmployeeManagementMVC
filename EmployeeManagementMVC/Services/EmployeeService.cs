using System.Net.Http.Headers;
using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Services;

public class EmployeeService : IEmployeeService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public EmployeeService(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    private void AddToken()
    {
        var token =
            _httpContextAccessor.HttpContext!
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

    public async Task<List<EmployeeDto>> GetAllAsync()
    {
        AddToken();

        var response =
            await _httpClient.GetAsync(
                "api/employees");

        if (!response.IsSuccessStatusCode)
            return new List<EmployeeDto>();

        return await response.Content
            .ReadFromJsonAsync<List<EmployeeDto>>()
            ?? new List<EmployeeDto>();
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        AddToken();

        var response =
            await _httpClient.GetAsync(
                $"api/employees/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content
            .ReadFromJsonAsync<EmployeeDto>();
    }

    public async Task<bool> CreateAsync(
        EmployeeCreateDto dto)
    {
        AddToken();

        var response =
            await _httpClient.PostAsJsonAsync(
                "api/employees",
                dto);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(
        int id,
        EmployeeUpdateDto dto)
    {
        AddToken();

        var response =
            await _httpClient.PutAsJsonAsync(
                $"api/employees/{id}",
                dto);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        AddToken();

        var response =
            await _httpClient.DeleteAsync(
                $"api/employees/{id}");

        return response.IsSuccessStatusCode;
    }
}