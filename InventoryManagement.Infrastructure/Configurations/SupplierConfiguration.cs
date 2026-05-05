using InventoryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for Supplier
/// </summary>
public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(s => s.Contact)
            .HasMaxLength(100);
            
        builder.Property(s => s.Address)
            .HasMaxLength(300);
            
        builder.Property(s => s.Email)
            .HasMaxLength(100);
            
        builder.Property(s => s.Phone)
            .HasMaxLength(20);
            
        builder.HasQueryFilter(s => !s.IsDeleted);
        
        builder.HasIndex(s => s.Name);
        builder.HasIndex(s => s.Email);
    }
}
