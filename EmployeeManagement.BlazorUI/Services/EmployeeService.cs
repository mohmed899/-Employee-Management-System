using System.Net.Http.Json;
using EmployeeManagement.BlazorUI.Models;

namespace EmployeeManagement.BlazorUI.Services;

public class EmployeeService
{
    private readonly HttpClient _httpClient;

    public EmployeeService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<EmployeeDto>>("api/employees");
            return result ?? new List<EmployeeDto>();
        }
        catch (Exception)
        {
            return new List<EmployeeDto>();
        }
    }

    public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<EmployeeDto>($"api/employees/{id}");
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<EmployeeDto?> CreateEmployeeAsync(EmployeeDto employee)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/employees", employee);
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<EmployeeDto>();
            }
            
            return null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<EmployeeDto?> UpdateEmployeeAsync(int id, EmployeeDto employee)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/employees/{id}", employee);
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<EmployeeDto>();
            }
            
            return null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/employees/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<DepartmentDto>>("api/departments");
            return result ?? new List<DepartmentDto>();
        }
        catch (Exception)
        {
            return new List<DepartmentDto>();
        }
    }

    public async Task<List<EmployeeDto>> GetManagersAsync()
    {
        try
        {
            var employees = await GetAllEmployeesAsync();
            return employees;
        }
        catch (Exception)
        {
            return new List<EmployeeDto>();
        }
    }
}

