namespace SalaryBudgetTracker.Application.DTOs.SalaryEntries;

public class CreateSalaryEntryDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal GrossSalary { get; set; }
    public List<CreatePayslipDeductionDto> Deductions { get; set; } = new();
}

public class CreatePayslipDeductionDto
{
    public int DeductionType { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
