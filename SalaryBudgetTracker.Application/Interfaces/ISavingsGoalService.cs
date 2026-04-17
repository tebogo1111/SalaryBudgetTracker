using System.Threading.Tasks;
using SalaryBudgetTracker.Application.DTOs.SavingsGoals;

namespace SalaryBudgetTracker.Application.Interfaces;

public interface ISavingsGoalService
{
    Task CreateSavingsGoalAsync(string userId, CreateSavingsGoalDto dto);
    Task<SavingsGoalDto?> GetSavingsGoalAsync(string userId, int year, int month);
}
