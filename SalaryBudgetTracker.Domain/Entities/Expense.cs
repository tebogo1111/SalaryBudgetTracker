using SalaryBudgetTracker.Domain.Common;
using SalaryBudgetTracker.Domain.Enums;

namespace SalaryBudgetTracker.Domain.Entities;

public class Expense : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }

    public string Name { get; set; } = string.Empty;
    public ExpenseCategory Category { get; set; }
    public decimal Amount { get; set; }
    public bool IsFixed { get; set; }

    public ApplicationUser? User { get; set; }
}