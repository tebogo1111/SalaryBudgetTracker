using Microsoft.EntityFrameworkCore;
using SalaryBudgetTracker.Domain.Entities;
using System.Reflection.Emit;

namespace SalaryBudgetTracker.Infrastructure.Persistence.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<SalaryEntry> SalaryEntries => Set<SalaryEntry>();
    public DbSet<PayslipDeduction> PayslipDeductions => Set<PayslipDeduction>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<DebitOrder> DebitOrders => Set<DebitOrder>();
    public DbSet<SavingsGoal> SavingsGoals => Set<SavingsGoal>();
    public DbSet<MonthlyBudgetSummary> MonthlyBudgetSummaries => Set<MonthlyBudgetSummary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}