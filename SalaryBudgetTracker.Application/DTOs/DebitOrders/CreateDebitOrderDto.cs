namespace SalaryBudgetTracker.Application.DTOs.DebitOrders;

public class CreateDebitOrderDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int DayOfMonth { get; set; }
    public bool IsActive { get; set; } = true;
}
