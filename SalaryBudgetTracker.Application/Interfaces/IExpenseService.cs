using System.Collections.Generic;
using System.Threading.Tasks;
using SalaryBudgetTracker.Application.DTOs.Expenses;

namespace SalaryBudgetTracker.Application.Interfaces;

public interface IExpenseService
{
    Task CreateExpenseAsync(string userId, CreateExpenseDto dto);
    Task<List<ExpenseDto>> GetExpensesAsync(string userId, int year, int month);
}
