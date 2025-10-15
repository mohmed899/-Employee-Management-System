using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EmployeeManagement.BlazorUI.Models;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace EmployeeManagement.BlazorUI.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly ProtectedLocalStorage _localStorage;
    private const string TokenKey = "authToken";
    private const string UsernameKey = "username";

    public AuthService(HttpClient httpClient, ProtectedLocalStorage localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public bool IsAuthenticated { get; private set; }
    public string? CurrentUsername { get; private set; }

    public async Task<bool> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("https://localhost:7118/api/auth/login", request);
            
            if (response.IsSuccessStatusCode)
            {
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
                
                if (loginResponse != null)
                {
                    await _localStorage.SetAsync(TokenKey, loginResponse.Token);
                    await _localStorage.SetAsync(UsernameKey, loginResponse.Username);
                    
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new AuthenticationHeaderValue("Bearer", loginResponse.Token);
                    
                    IsAuthenticated = true;
                    CurrentUsername = loginResponse.Username;
                    
                    return true;
                }
            }
            
            return false;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task LogoutAsync()
    {
        await _localStorage.DeleteAsync(TokenKey);
        await _localStorage.DeleteAsync(UsernameKey);
        
        _httpClient.DefaultRequestHeaders.Authorization = null;
        IsAuthenticated = false;
        CurrentUsername = null;
    }

    public async Task<bool> InitializeAsync()
    {
        try
        {
            var tokenResult = await _localStorage.GetAsync<string>(TokenKey);
            var usernameResult = await _localStorage.GetAsync<string>(UsernameKey);
            
            if (tokenResult.Success && !string.IsNullOrEmpty(tokenResult.Value))
            {
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", tokenResult.Value);
                
                IsAuthenticated = true;
                CurrentUsername = usernameResult.Value;
                
                return true;
            }
        }
        catch (Exception)
        {
        }
        
        return false;
    }
}

