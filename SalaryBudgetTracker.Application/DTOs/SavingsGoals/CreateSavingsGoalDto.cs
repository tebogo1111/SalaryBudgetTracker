namespace SalaryBudgetTracker.Application.DTOs.SavingsGoals;

public class CreateSavingsGoalDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TargetAmount { get; set; }
}
