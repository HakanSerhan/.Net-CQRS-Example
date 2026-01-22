using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class Cart : BaseEntity
{
    public Guid CustomerId { get; set; }
    public DateTime? ExpiresAt { get; set; }
    
    // Computed Properties
    public decimal TotalAmount => Items.Sum(x => x.TotalPrice);
    public int TotalItems => Items.Sum(x => x.Quantity);
    
    // Navigation Properties
    public virtual Customer Customer { get; set; } = null!;
    public virtual ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}

