namespace SalaryBudgetTracker.Application.DTOs.SalaryEntries;

public class SalaryEntryDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal GrossSalary { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }
    public List<PayslipDeductionDto> Deductions { get; set; } = new();
}

public class PayslipDeductionDto
{
    public int DeductionType { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
