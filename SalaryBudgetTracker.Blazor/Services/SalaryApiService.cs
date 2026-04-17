using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SalaryBudgetTracker.Blazor.Models;
using System.Collections.Generic;

namespace SalaryBudgetTracker.Blazor.Services;

public class SalaryApiService
{
    private readonly HttpClient _http;
    public SalaryApiService(HttpClient http) => _http = http;

    public async Task<bool> CreateAsync(SalaryEntryRequest model)
    {
        var response = await _http.PostAsJsonAsync("api/salaryentries", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<SalaryEntryResponse?> GetByMonthAsync(int year, int month)
    {
        try
        {
            return await _http.GetFromJsonAsync<SalaryEntryResponse>($"api/salaryentries/{year}/{month}");
        }
        catch (HttpRequestException ex)
        {
            // Optionally log ex
            return null;
        }
    }
}
