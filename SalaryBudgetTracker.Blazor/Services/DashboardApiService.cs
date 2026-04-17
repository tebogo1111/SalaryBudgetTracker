using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SalaryBudgetTracker.Blazor.Models;

namespace SalaryBudgetTracker.Blazor.Services;

public class DashboardApiService
{
    private readonly HttpClient _http;
    public DashboardApiService(HttpClient http) => _http = http;

    public async Task<DashboardSummaryResponse?> GetSummaryAsync(int year, int month)
    {
        try
        {
            return await _http.GetFromJsonAsync<DashboardSummaryResponse>($"api/dashboard/{year}/{month}");
        }
        catch (HttpRequestException ex)
        {
            // Optionally log ex
            return null;
        }
    }
}
