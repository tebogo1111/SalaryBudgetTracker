namespace SalaryBudgetTracker.Application.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public decimal GrossSalary { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal TotalDebitOrders { get; set; }
    public decimal RemainingBalance { get; set; }
    public decimal SavingsTarget { get; set; }
    public decimal ActualSaved { get; set; }
}
