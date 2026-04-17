using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalaryBudgetTracker.Domain.Entities;

namespace SalaryBudgetTracker.Infrastructure.Persistence.Configurations;

public class DebitOrderConfiguration : IEntityTypeConfiguration<DebitOrder>
{
    public void Configure(EntityTypeBuilder<DebitOrder> builder)
    {
        builder.ToTable("DebitOrders");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Amount)
            .HasColumnType("decimal(18,2)");

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}