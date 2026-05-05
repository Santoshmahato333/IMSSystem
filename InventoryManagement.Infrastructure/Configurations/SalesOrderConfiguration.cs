using InventoryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.Infrastructure.Configurations;

public class SalesOrderConfiguration : IEntityTypeConfiguration<SalesOrder>
{
    public void Configure(EntityTypeBuilder<SalesOrder> builder)
    {
        builder.HasKey(so => so.Id);
        
        builder.Property(so => so.TotalAmount)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(so => so.Notes)
            .HasMaxLength(1000);
            
        builder.Property(so => so.InvoiceNumber)
            .HasMaxLength(50);
            
        builder.HasOne(so => so.Customer)
            .WithMany(c => c.SalesOrders)
            .HasForeignKey(so => so.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasIndex(so => so.OrderDate);
        builder.HasIndex(so => so.Status);
        builder.HasIndex(so => so.InvoiceNumber);
    }
}

public class SalesOrderItemConfiguration : IEntityTypeConfiguration<SalesOrderItem>
{
    public void Configure(EntityTypeBuilder<SalesOrderItem> builder)
    {
        builder.HasKey(soi => soi.Id);
        
        builder.Property(soi => soi.UnitPrice)
            .HasColumnType("decimal(18,2)");
            
        builder.Ignore(soi => soi.TotalPrice);
            
        builder.HasOne(soi => soi.SalesOrder)
            .WithMany(so => so.Items)
            .HasForeignKey(soi => soi.SalesOrderId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(soi => soi.Product)
            .WithMany(p => p.SalesOrderItems)
            .HasForeignKey(soi => soi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
