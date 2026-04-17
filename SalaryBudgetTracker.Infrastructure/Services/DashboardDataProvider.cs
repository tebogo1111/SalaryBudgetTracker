using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalaryBudgetTracker.Application.DTOs.Dashboard;
using SalaryBudgetTracker.Application.Interfaces;
using SalaryBudgetTracker.Infrastructure.Persistence.Context;

namespace SalaryBudgetTracker.Infrastructure.Services;

public class DashboardDataProvider : IDashboardDataProvider
{
    private readonly ApplicationDbContext _db;
    public DashboardDataProvider(ApplicationDbContext db) => _db = db;

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(string userId, int year, int month)
    {
        // Demo: return zeros if no data
        return new DashboardSummaryDto
        {
            GrossSalary = 0,
            TotalDeductions = 0,
            NetSalary = 0,
            TotalExpenses = 0,
            TotalDebitOrders = 0,
            RemainingBalance = 0,
            SavingsTarget = 0,
            ActualSaved = 0
        };
    }
}
