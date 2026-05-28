using LegacyEcommerce.Modern.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LegacyEcommerce.Modern.Web.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(o => o.OrderId);
        builder.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
        builder.Property(o => o.ShippingAddress).HasMaxLength(500);
        builder.Property(o => o.Status).HasMaxLength(50).HasDefaultValue("Pending");
        builder.Property(o => o.UserId).HasMaxLength(450).IsRequired();
    }
}
