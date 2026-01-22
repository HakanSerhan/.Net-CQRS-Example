using MediatR;

namespace ECommerce.Application.Features.Carts.Queries.GetCart;

public record GetCartQuery(Guid CustomerId) : IRequest<CartDto?>;

public class CartDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
    public int TotalItems { get; set; }
    public IReadOnlyList<CartItemDto> Items { get; set; } = new List<CartItemDto>();
}

public class CartItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}

