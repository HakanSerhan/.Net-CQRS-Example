using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Stocks.Commands.ReserveStock;

public class ReserveStockCommandHandler : IRequestHandler<ReserveStockCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public ReserveStockCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(ReserveStockCommand request, CancellationToken cancellationToken)
    {
        var stock = await _unitOfWork.Stocks.GetByProductIdAsync(request.ProductId, cancellationToken);
        if (stock == null)
        {
            throw new NotFoundException("Stock", request.ProductId);
        }

        if (stock.AvailableQuantity < request.Quantity)
        {
            throw new InsufficientStockException(request.ProductId, request.Quantity, stock.AvailableQuantity);
        }

        var success = await _unitOfWork.Stocks.ReserveStockAsync(request.ProductId, request.Quantity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return success;
    }
}

