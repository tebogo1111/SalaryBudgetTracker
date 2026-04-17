using SalaryBudgetTracker.Domain.Common;

namespace SalaryBudgetTracker.Domain.Entities;

public class MonthlyBudgetSummary : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }

    public decimal GrossSalary { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal TotalDebitOrders { get; set; }
    public decimal RemainingBalance { get; set; }
    public decimal SavingsTarget { get; set; }
    public decimal ActualSaved { get; set; }

    public ApplicationUser? User { get; set; }
}