namespace SalaryBudgetTracker.Application.DTOs.Expenses;

public class CreateExpenseDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Category { get; set; }
    public decimal Amount { get; set; }
    public bool IsFixed { get; set; }
}
