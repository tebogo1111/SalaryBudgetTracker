using SalaryBudgetTracker.Domain.Common;

namespace SalaryBudgetTracker.Domain.Entities;

public class DebitOrder : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int DayOfMonth { get; set; }
    public bool IsActive { get; set; } = true;

    public ApplicationUser? User { get; set; }
}