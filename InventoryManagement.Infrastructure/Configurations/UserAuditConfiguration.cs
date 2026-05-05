using InventoryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.Infrastructure.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        
        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.PasswordHash)
            .IsRequired();
            
        builder.HasIndex(u => u.Email).IsUnique();
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.EntityName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(a => a.Action)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.HasIndex(a => new { a.EntityName, a.EntityId });
        builder.HasIndex(a => a.ChangedAt);
    }
}

public class StockTransactionConfiguration : IEntityTypeConfiguration<StockTransaction>
{
    public void Configure(EntityTypeBuilder<StockTransaction> builder)
    {
        builder.HasKey(st => st.Id);
        
        builder.Property(st => st.Reference)
            .HasMaxLength(100);
            
        builder.Property(st => st.Reason)
            .HasMaxLength(500);
            
        builder.HasOne(st => st.Product)
            .WithMany()
            .HasForeignKey(st => st.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(st => st.Warehouse)
            .WithMany()
            .HasForeignKey(st => st.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasIndex(st => st.TransactionDate);
        builder.HasIndex(st => st.ProductId);
    }
}
