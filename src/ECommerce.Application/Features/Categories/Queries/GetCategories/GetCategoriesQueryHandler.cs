using AutoMapper;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries.GetCategories;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, IReadOnlyList<CategoryDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetCategoriesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = request.OnlyRoot 
            ? await _unitOfWork.Categories.GetRootCategoriesAsync(cancellationToken)
            : await _unitOfWork.Categories.GetAllAsync(cancellationToken);

        return _mapper.Map<IReadOnlyList<CategoryDto>>(categories);
    }
}

