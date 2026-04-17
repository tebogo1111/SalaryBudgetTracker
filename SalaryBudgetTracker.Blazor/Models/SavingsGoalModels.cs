namespace SalaryBudgetTracker.Blazor.Models;

public class SavingsGoalRequest
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TargetAmount { get; set; }
}

public class SavingsGoalResponse
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TargetAmount { get; set; }
    public decimal ActualSavedAmount { get; set; }
}
