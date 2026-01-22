using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;

public record UpdateOrderStatusCommand : IRequest<bool>
{
    public Guid OrderId { get; init; }
    public OrderStatus Status { get; init; }
}

