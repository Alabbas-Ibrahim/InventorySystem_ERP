using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Persistence.Configurations;

public class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
{
    public void Configure(EntityTypeBuilder<InventoryItem> builder)
    {
        builder.HasKey(ii => ii.Id);

        builder.HasOne(ii => ii.Product)
            .WithMany(p => p.InventoryItems)
            .HasForeignKey(ii => ii.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(ii => ii.Warehouse)
            .WithMany(w => w.InventoryItems)
            .HasForeignKey(ii => ii.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(ii => ii.OnHand, q =>
        {
            q.Property(p => p.Value)
                .HasColumnName("OnHand")
                .IsRequired();
        });

        builder.HasIndex(ii => new { ii.ProductId, ii.WarehouseId }).IsUnique();
    }
}