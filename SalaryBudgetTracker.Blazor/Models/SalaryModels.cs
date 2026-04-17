namespace SalaryBudgetTracker.Blazor.Models;
using System.Collections.Generic;

public class SalaryEntryRequest
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal GrossSalary { get; set; }
    public List<PayslipDeductionRequest> Deductions { get; set; } = new();
}

public class PayslipDeductionRequest
{
    public int DeductionType { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class SalaryEntryResponse
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal GrossSalary { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }
    public List<PayslipDeductionResponse> Deductions { get; set; } = new();
}

public class PayslipDeductionResponse
{
    public int DeductionType { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
