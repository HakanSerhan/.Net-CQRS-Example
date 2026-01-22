using AutoMapper;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Customers.Queries.GetCustomerProfile;

public class GetCustomerProfileQueryHandler : IRequestHandler<GetCustomerProfileQuery, CustomerProfileDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetCustomerProfileQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CustomerProfileDto?> Handle(GetCustomerProfileQuery request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetCustomerWithAddressesAsync(request.CustomerId, cancellationToken);
        
        if (customer == null)
            return null;

        var dto = _mapper.Map<CustomerProfileDto>(customer);
        dto.FullName = customer.FullName;
        dto.Addresses = _mapper.Map<IReadOnlyList<AddressDto>>(customer.Addresses);
        
        return dto;
    }
}

