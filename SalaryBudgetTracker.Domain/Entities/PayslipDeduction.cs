using SalaryBudgetTracker.Domain.Common;
using SalaryBudgetTracker.Domain.Enums;

namespace SalaryBudgetTracker.Domain.Entities;

public class PayslipDeduction : BaseEntity
{
    public Guid SalaryEntryId { get; set; }
    public DeductionType DeductionType { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }

    public SalaryEntry? SalaryEntry { get; set; }
}