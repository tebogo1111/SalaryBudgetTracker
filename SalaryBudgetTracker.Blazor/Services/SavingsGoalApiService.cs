using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SalaryBudgetTracker.Blazor.Models;

namespace SalaryBudgetTracker.Blazor.Services;

public class SavingsGoalApiService
{
    private readonly HttpClient _http;
    public SavingsGoalApiService(HttpClient http) => _http = http;

    public async Task<bool> CreateAsync(SavingsGoalRequest model)
    {
        var response = await _http.PostAsJsonAsync("api/savingsgoals", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<SavingsGoalResponse?> GetByMonthAsync(int year, int month)
    {
        try
        {
            return await _http.GetFromJsonAsync<SavingsGoalResponse>($"api/savingsgoals/{year}/{month}");
        }
        catch (HttpRequestException ex)
        {
            // Optionally log ex
            return null;
        }
    }
}
