using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Carts.Commands.UpdateCartItem;

public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCartItemCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(request.CustomerId, cancellationToken);
        if (cart == null)
        {
            throw new NotFoundException(nameof(Cart), request.CustomerId);
        }

        var cartItem = cart.Items.FirstOrDefault(x => x.Id == request.CartItemId);
        if (cartItem == null)
        {
            throw new NotFoundException(nameof(CartItem), request.CartItemId);
        }

        // Check stock
        var stock = await _unitOfWork.Stocks.GetByProductIdAsync(cartItem.ProductId, cancellationToken);
        if (stock == null || stock.AvailableQuantity < request.Quantity)
        {
            throw new InsufficientStockException(
                cartItem.ProductId, 
                request.Quantity, 
                stock?.AvailableQuantity ?? 0);
        }

        cartItem.Quantity = request.Quantity;
        cartItem.UpdatedAt = DateTime.UtcNow;
        cart.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

