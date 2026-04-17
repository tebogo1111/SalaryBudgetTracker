using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalaryBudgetTracker.Domain.Entities;

namespace SalaryBudgetTracker.Infrastructure.Persistence.Configurations;

public class MonthlyBudgetSummaryConfiguration : IEntityTypeConfiguration<MonthlyBudgetSummary>
{
    public void Configure(EntityTypeBuilder<MonthlyBudgetSummary> builder)
    {
        builder.ToTable("MonthlyBudgetSummaries");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.GrossSalary).HasColumnType("decimal(18,2)");
        builder.Property(x => x.TotalDeductions).HasColumnType("decimal(18,2)");
        builder.Property(x => x.NetSalary).HasColumnType("decimal(18,2)");
        builder.Property(x => x.TotalExpenses).HasColumnType("decimal(18,2)");
        builder.Property(x => x.TotalDebitOrders).HasColumnType("decimal(18,2)");
        builder.Property(x => x.RemainingBalance).HasColumnType("decimal(18,2)");
        builder.Property(x => x.SavingsTarget).HasColumnType("decimal(18,2)");
        builder.Property(x => x.ActualSaved).HasColumnType("decimal(18,2)");

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.Year, x.Month })
            .IsUnique();
    }
}