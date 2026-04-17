namespace SalaryBudgetTracker.Application.DTOs.SavingsGoals;

public class SavingsGoalDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TargetAmount { get; set; }
    public decimal ActualSavedAmount { get; set; }
}
