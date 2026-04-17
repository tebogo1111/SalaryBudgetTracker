namespace SalaryBudgetTracker.Blazor.Models;

public class DebitOrderRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int DayOfMonth { get; set; }
    public bool IsActive { get; set; } = true;
}

public class DebitOrderResponse
{
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int DayOfMonth { get; set; }
    public bool IsActive { get; set; }
}
