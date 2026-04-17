using SalaryBudgetTracker.Domain.Common;

namespace SalaryBudgetTracker.Domain.Entities;

public class SalaryEntry : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }

    public decimal GrossSalary { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }

    public ApplicationUser? User { get; set; }
    public ICollection<PayslipDeduction> PayslipDeductions { get; set; } = new List<PayslipDeduction>();
}