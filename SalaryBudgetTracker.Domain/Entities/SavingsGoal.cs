using SalaryBudgetTracker.Domain.Common;

namespace SalaryBudgetTracker.Domain.Entities;

public class SavingsGoal : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }

    public decimal TargetAmount { get; set; }
    public decimal ActualSavedAmount { get; set; }

    public ApplicationUser? User { get; set; }
}
