using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SalaryBudgetTracker.Blazor.Models;

namespace SalaryBudgetTracker.Blazor.Services;

public class AuthApiService
{
    private readonly HttpClient _http;
    public AuthApiService(HttpClient http) => _http = http;

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest model)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", model);
        if (!response.IsSuccessStatusCode)
        {
            return new AuthResponse { Success = false, Message = $"Registration failed: {response.ReasonPhrase}" };
        }
        return await response.Content.ReadFromJsonAsync<AuthResponse>();
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest model)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", model);
        if (!response.IsSuccessStatusCode)
        {
            return new AuthResponse { Success = false, Message = $"Login failed: {response.ReasonPhrase}" };
        }
        return await response.Content.ReadFromJsonAsync<AuthResponse>();
    }
}
