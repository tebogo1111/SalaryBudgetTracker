using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalaryBudgetTracker.Domain.Entities;

namespace SalaryBudgetTracker.Infrastructure.Persistence.Configurations;

public class SalaryEntryConfiguration : IEntityTypeConfiguration<SalaryEntry>
{
    public void Configure(EntityTypeBuilder<SalaryEntry> builder)
    {
        builder.ToTable("SalaryEntries");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.GrossSalary)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.TotalDeductions)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.NetSalary)
            .HasColumnType("decimal(18,2)");

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.PayslipDeductions)
            .WithOne(x => x.SalaryEntry)
            .HasForeignKey(x => x.SalaryEntryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.UserId, x.Year, x.Month })
            .IsUnique();
    }
}