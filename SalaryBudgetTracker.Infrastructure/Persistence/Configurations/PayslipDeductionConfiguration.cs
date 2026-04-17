using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalaryBudgetTracker.Domain.Entities;

namespace SalaryBudgetTracker.Infrastructure.Persistence.Configurations;

public class PayslipDeductionConfiguration : IEntityTypeConfiguration<PayslipDeduction>
{
    public void Configure(EntityTypeBuilder<PayslipDeduction> builder)
    {
        builder.ToTable("PayslipDeductions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Amount)
            .HasColumnType("decimal(18,2)");
    }
}