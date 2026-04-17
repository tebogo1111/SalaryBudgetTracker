using System.Threading.Tasks;
using SalaryBudgetTracker.Application.DTOs.Dashboard;
using SalaryBudgetTracker.Application.Interfaces;

namespace SalaryBudgetTracker.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardDataProvider _dataProvider;
    public DashboardService(IDashboardDataProvider dataProvider) => _dataProvider = dataProvider;

    public Task<DashboardSummaryDto> GetDashboardSummaryAsync(string userId, int year, int month)
        => _dataProvider.GetDashboardSummaryAsync(userId, year, month);
}
