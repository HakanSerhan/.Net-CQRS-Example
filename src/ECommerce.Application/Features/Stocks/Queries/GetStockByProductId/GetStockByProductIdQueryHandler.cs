using AutoMapper;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Stocks.Queries.GetStockByProductId;

public class GetStockByProductIdQueryHandler : IRequestHandler<GetStockByProductIdQuery, StockDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetStockByProductIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<StockDto?> Handle(GetStockByProductIdQuery request, CancellationToken cancellationToken)
    {
        var stock = await _unitOfWork.Stocks.GetByProductIdAsync(request.ProductId, cancellationToken);
        
        if (stock == null)
            return null;

        var dto = _mapper.Map<StockDto>(stock);
        dto.AvailableQuantity = stock.AvailableQuantity;
        dto.IsLowStock = stock.IsLowStock;
        
        return dto;
    }
}

