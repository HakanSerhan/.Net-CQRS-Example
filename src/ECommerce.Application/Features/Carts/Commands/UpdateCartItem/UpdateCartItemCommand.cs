using MediatR;

namespace ECommerce.Application.Features.Carts.Commands.UpdateCartItem;

public record UpdateCartItemCommand : IRequest<bool>
{
    public Guid CustomerId { get; init; }
    public Guid CartItemId { get; init; }
    public int Quantity { get; init; }
}

