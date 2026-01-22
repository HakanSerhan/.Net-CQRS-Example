using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.ToTable("Stocks");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.WarehouseLocation)
            .HasMaxLength(100);

        builder.Ignore(x => x.AvailableQuantity);
        builder.Ignore(x => x.IsLowStock);

        builder.HasIndex(x => x.ProductId).IsUnique();
    }
}

