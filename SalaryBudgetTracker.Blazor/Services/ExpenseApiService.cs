using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SalaryBudgetTracker.Blazor.Models;
using System.Collections.Generic;

namespace SalaryBudgetTracker.Blazor.Services;

public class ExpenseApiService
{
    private readonly HttpClient _http;
    public ExpenseApiService(HttpClient http) => _http = http;

    public async Task<bool> CreateAsync(ExpenseRequest model)
    {
        var response = await _http.PostAsJsonAsync("api/expenses", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<ExpenseResponse>?> GetByMonthAsync(int year, int month)
    {
        try
        {
            return await _http.GetFromJsonAsync<List<ExpenseResponse>>($"api/expenses/{year}/{month}");
        }
        catch (HttpRequestException ex)
        {
            // Optionally log ex
            return null;
        }
    }
}
