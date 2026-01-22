using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Stock : BaseEntity
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public int ReservedQuantity { get; set; }
    public int MinimumQuantity { get; set; } = 0;
    public string? WarehouseLocation { get; set; }
    public DateTime LastRestockedAt { get; set; }
    
    // Computed Property
    public int AvailableQuantity => Quantity - ReservedQuantity;
    public bool IsLowStock => AvailableQuantity <= MinimumQuantity;
    
    // Navigation Properties
    public virtual Product Product { get; set; } = null!;
}

