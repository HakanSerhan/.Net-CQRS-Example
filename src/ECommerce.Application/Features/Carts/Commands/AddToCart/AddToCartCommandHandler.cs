using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Carts.Commands.AddToCart;

public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddToCartCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        // Get or create cart
        var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(request.CustomerId, cancellationToken);
        if (cart == null)
        {
            cart = new Cart
            {
                Id = Guid.NewGuid(),
                CustomerId = request.CustomerId,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Carts.AddAsync(cart, cancellationToken);
        }

        // Get product
        var product = await _unitOfWork.Products.GetProductWithStockAsync(request.ProductId, cancellationToken);
        if (product == null)
        {
            throw new NotFoundException(nameof(Product), request.ProductId);
        }

        if (!product.IsActive)
        {
            throw new BadRequestException("Product is not available");
        }

        // Check stock
        if (product.Stock == null || product.Stock.AvailableQuantity < request.Quantity)
        {
            throw new InsufficientStockException(
                request.ProductId, 
                request.Quantity, 
                product.Stock?.AvailableQuantity ?? 0);
        }

        // Check if item already exists in cart
        var existingItem = cart.Items.FirstOrDefault(x => x.ProductId == request.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += request.Quantity;
            existingItem.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            var cartItem = new CartItem
            {
                Id = Guid.NewGuid(),
                CartId = cart.Id,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                UnitPrice = product.DiscountPrice ?? product.Price,
                CreatedAt = DateTime.UtcNow
            };
            cart.Items.Add(cartItem);
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

