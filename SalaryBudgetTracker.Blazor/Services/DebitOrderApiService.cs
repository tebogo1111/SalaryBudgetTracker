using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SalaryBudgetTracker.Blazor.Models;
using System.Collections.Generic;

namespace SalaryBudgetTracker.Blazor.Services;

public class DebitOrderApiService
{
    private readonly HttpClient _http;
    public DebitOrderApiService(HttpClient http) => _http = http;

    public async Task<bool> CreateAsync(DebitOrderRequest model)
    {
        var response = await _http.PostAsJsonAsync("api/debitorders", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<DebitOrderResponse>?> GetAllAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<DebitOrderResponse>>("api/debitorders");
        }
        catch (HttpRequestException ex)
        {
            // Optionally log ex
            return null;
        }
    }
}
