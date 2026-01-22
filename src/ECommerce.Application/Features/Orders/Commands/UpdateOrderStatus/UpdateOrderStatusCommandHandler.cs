using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderStatusCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(request.OrderId, cancellationToken);
        if (order == null)
        {
            throw new NotFoundException(nameof(Order), request.OrderId);
        }

        // Validate status transition
        ValidateStatusTransition(order.Status, request.Status);

        order.Status = request.Status;
        order.UpdatedAt = DateTime.UtcNow;

        switch (request.Status)
        {
            case OrderStatus.Confirmed:
                order.ConfirmedAt = DateTime.UtcNow;
                // Confirm stock reservation
                foreach (var item in order.Items)
                {
                    await _unitOfWork.Stocks.ConfirmStockReservationAsync(item.ProductId, item.Quantity, cancellationToken);
                }
                break;
            case OrderStatus.Shipped:
                order.ShippedAt = DateTime.UtcNow;
                break;
            case OrderStatus.Delivered:
                order.DeliveredAt = DateTime.UtcNow;
                break;
            case OrderStatus.Cancelled:
                order.CancelledAt = DateTime.UtcNow;
                // Release reserved stock
                foreach (var item in order.Items)
                {
                    await _unitOfWork.Stocks.ReleaseStockAsync(item.ProductId, item.Quantity, cancellationToken);
                }
                break;
        }

        await _unitOfWork.Orders.UpdateAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static void ValidateStatusTransition(OrderStatus currentStatus, OrderStatus newStatus)
    {
        var validTransitions = new Dictionary<OrderStatus, OrderStatus[]>
        {
            { OrderStatus.Pending, new[] { OrderStatus.Confirmed, OrderStatus.Cancelled } },
            { OrderStatus.Confirmed, new[] { OrderStatus.Processing, OrderStatus.Cancelled } },
            { OrderStatus.Processing, new[] { OrderStatus.Shipped, OrderStatus.Cancelled } },
            { OrderStatus.Shipped, new[] { OrderStatus.Delivered } },
            { OrderStatus.Delivered, new[] { OrderStatus.Refunded } },
            { OrderStatus.Cancelled, Array.Empty<OrderStatus>() },
            { OrderStatus.Refunded, Array.Empty<OrderStatus>() }
        };

        if (!validTransitions.TryGetValue(currentStatus, out var allowedStatuses) || 
            !allowedStatuses.Contains(newStatus))
        {
            throw new BadRequestException($"Cannot transition order from {currentStatus} to {newStatus}");
        }
    }
}

