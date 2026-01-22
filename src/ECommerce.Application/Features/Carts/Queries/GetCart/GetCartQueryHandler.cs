using AutoMapper;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Carts.Queries.GetCart;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetCartQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CartDto?> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(request.CustomerId, cancellationToken);
        
        if (cart == null)
            return null;

        var dto = _mapper.Map<CartDto>(cart);
        dto.TotalAmount = cart.TotalAmount;
        dto.TotalItems = cart.TotalItems;
        dto.Items = _mapper.Map<IReadOnlyList<CartItemDto>>(cart.Items);
        
        return dto;
    }
}

