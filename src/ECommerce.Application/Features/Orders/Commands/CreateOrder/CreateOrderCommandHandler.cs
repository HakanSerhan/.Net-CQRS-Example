using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, CreateOrderResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateOrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            // Get cart with items
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(request.CustomerId, cancellationToken);
            if (cart == null || !cart.Items.Any())
            {
                throw new BadRequestException("Cart is empty");
            }

            // Get shipping address
            Address? shippingAddress = null;
            if (request.ShippingAddressId.HasValue)
            {
                shippingAddress = await _unitOfWork.Addresses.GetByIdAsync(request.ShippingAddressId.Value, cancellationToken);
                if (shippingAddress == null || shippingAddress.CustomerId != request.CustomerId)
                {
                    throw new NotFoundException(nameof(Address), request.ShippingAddressId.Value);
                }
            }

            // Generate order number
            var orderNumber = await _unitOfWork.Orders.GenerateOrderNumberAsync(cancellationToken);

            // Create order
            var order = new Order
            {
                Id = Guid.NewGuid(),
                OrderNumber = orderNumber,
                CustomerId = request.CustomerId,
                Status = OrderStatus.Pending,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow,
                ShippingFirstName = request.ShippingFirstName ?? shippingAddress?.FirstName ?? string.Empty,
                ShippingLastName = request.ShippingLastName ?? shippingAddress?.LastName ?? string.Empty,
                ShippingStreet = request.ShippingStreet ?? shippingAddress?.Street ?? string.Empty,
                ShippingStreet2 = request.ShippingStreet2 ?? shippingAddress?.Street2,
                ShippingCity = request.ShippingCity ?? shippingAddress?.City ?? string.Empty,
                ShippingState = request.ShippingState ?? shippingAddress?.State,
                ShippingCountry = request.ShippingCountry ?? shippingAddress?.Country ?? string.Empty,
                ShippingZipCode = request.ShippingZipCode ?? shippingAddress?.ZipCode ?? string.Empty,
                ShippingPhone = request.ShippingPhone ?? shippingAddress?.Phone
            };

            decimal subTotal = 0;

            // Create order items and reserve stock
            foreach (var cartItem in cart.Items)
            {
                var product = await _unitOfWork.Products.GetProductWithStockAsync(cartItem.ProductId, cancellationToken);
                if (product == null || !product.IsActive)
                {
                    throw new BadRequestException($"Product {cartItem.ProductId} is not available");
                }

                // Reserve stock
                var stockReserved = await _unitOfWork.Stocks.ReserveStockAsync(cartItem.ProductId, cartItem.Quantity, cancellationToken);
                if (!stockReserved)
                {
                    throw new InsufficientStockException(cartItem.ProductId, cartItem.Quantity, product.Stock?.AvailableQuantity ?? 0);
                }

                var orderItem = new OrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    ProductId = cartItem.ProductId,
                    ProductName = product.Name,
                    ProductSKU = product.SKU,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.UnitPrice,
                    DiscountAmount = 0,
                    TotalPrice = cartItem.TotalPrice,
                    CreatedAt = DateTime.UtcNow
                };

                order.Items.Add(orderItem);
                subTotal += orderItem.TotalPrice;
            }

            order.SubTotal = subTotal;
            order.ShippingCost = 0; // Can be calculated based on address/weight
            order.TaxAmount = subTotal * 0.18m; // 18% VAT
            order.DiscountAmount = 0;
            order.TotalAmount = order.SubTotal + order.ShippingCost + order.TaxAmount - order.DiscountAmount;

            await _unitOfWork.Orders.AddAsync(order, cancellationToken);

            // Clear cart
            await _unitOfWork.Carts.ClearCartAsync(request.CustomerId, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return new CreateOrderResponse
            {
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                TotalAmount = order.TotalAmount
            };
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

