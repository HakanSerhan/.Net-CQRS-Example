using AutoMapper;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries.GetOrders;

public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, PaginatedResult<OrderDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetOrdersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PaginatedResult<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var (orders, totalCount) = await _unitOfWork.Orders.GetOrdersPagedAsync(
            request.PageNumber,
            request.PageSize,
            request.CustomerId,
            request.Status,
            request.FromDate,
            request.ToDate,
            cancellationToken);

        var orderDtos = _mapper.Map<IReadOnlyList<OrderDto>>(orders);

        return PaginatedResult<OrderDto>.Create(orderDtos, totalCount, request.PageNumber, request.PageSize);
    }
}

