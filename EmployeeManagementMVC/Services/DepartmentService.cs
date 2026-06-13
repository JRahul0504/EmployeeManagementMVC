using System.Net.Http.Headers;
using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Services;

public class DepartmentService : IDepartmentService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public DepartmentService(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    private void AddToken()
    {
        var token = _httpContextAccessor
            .HttpContext?
            .Session
            .GetString("JWToken");

        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        AddToken();

        var response =
            await _httpClient.GetAsync("api/departments");

        if (!response.IsSuccessStatusCode)
            return new List<DepartmentDto>();

        return await response.Content
            .ReadFromJsonAsync<List<DepartmentDto>>()
            ?? new List<DepartmentDto>();
    }

    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        AddToken();

        var response =
            await _httpClient.GetAsync($"api/departments/{id}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content
            .ReadFromJsonAsync<DepartmentDto>();
    }

    public async Task<bool> CreateAsync(DepartmentDto dto)
    {
        AddToken();

        var response =
            await _httpClient.PostAsJsonAsync(
                "api/departments",
                dto);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(
        int id,
        DepartmentDto dto)
    {
        AddToken();

        var response =
            await _httpClient.PutAsJsonAsync(
                $"api/departments/{id}",
                dto);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        AddToken();

        var response =
            await _httpClient.DeleteAsync(
                $"api/departments/{id}");

        return response.IsSuccessStatusCode;
    }
}