using MediatR;

namespace ECommerce.Application.Features.Carts.Commands.RemoveFromCart;

public record RemoveFromCartCommand : IRequest<bool>
{
    public Guid CustomerId { get; init; }
    public Guid CartItemId { get; init; }
}

