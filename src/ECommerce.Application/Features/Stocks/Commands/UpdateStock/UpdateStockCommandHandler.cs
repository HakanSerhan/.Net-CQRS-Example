using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Stocks.Commands.UpdateStock;

public class UpdateStockCommandHandler : IRequestHandler<UpdateStockCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public UpdateStockCommandHandler(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<bool> Handle(UpdateStockCommand request, CancellationToken cancellationToken)
    {
        var stock = await _unitOfWork.Stocks.GetByProductIdAsync(request.ProductId, cancellationToken);
        if (stock == null)
        {
            throw new NotFoundException(nameof(Stock), request.ProductId);
        }

        stock.Quantity = request.Quantity;
        if (request.MinimumQuantity.HasValue)
            stock.MinimumQuantity = request.MinimumQuantity.Value;
        if (!string.IsNullOrEmpty(request.WarehouseLocation))
            stock.WarehouseLocation = request.WarehouseLocation;
        
        stock.LastRestockedAt = DateTime.UtcNow;
        stock.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Stocks.UpdateAsync(stock, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate product cache
        await _cacheService.RemoveAsync($"product_{request.ProductId}", cancellationToken);
        await _cacheService.RemoveByPrefixAsync("products_", cancellationToken);

        return true;
    }
}

