using System.Threading.Tasks;
using SalaryBudgetTracker.Application.DTOs.Dashboard;

namespace SalaryBudgetTracker.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(string userId, int year, int month);
}
