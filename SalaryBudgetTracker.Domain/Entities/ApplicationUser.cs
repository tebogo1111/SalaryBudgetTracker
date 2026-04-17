using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Identity;

namespace SalaryBudgetTracker.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
