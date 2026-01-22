using AutoMapper;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries.GetCategoryById;

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDetailDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetCategoryByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CategoryDetailDto?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(request.Id, cancellationToken);
        
        if (category == null)
            return null;

        var subCategories = await _unitOfWork.Categories.GetSubCategoriesAsync(request.Id, cancellationToken);
        
        var dto = _mapper.Map<CategoryDetailDto>(category);
        dto.SubCategories = _mapper.Map<IReadOnlyList<Categories.Queries.GetCategories.CategoryDto>>(subCategories);
        
        return dto;
    }
}

