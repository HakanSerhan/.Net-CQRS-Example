using AutoMapper;
using ECommerce.Application.Features.Products.Queries.GetProducts;
using ECommerce.Application.Features.Products.Queries.GetProductById;
using ECommerce.Application.Features.Categories.Queries.GetCategories;
using ECommerce.Application.Features.Categories.Queries.GetCategoryById;
using ECommerce.Application.Features.Customers.Queries.GetCustomerProfile;
using ECommerce.Application.Features.Carts.Queries.GetCart;
using ECommerce.Application.Features.Orders.Queries.GetOrders;
using ECommerce.Application.Features.Orders.Queries.GetOrderById;
using ECommerce.Application.Features.Stocks.Queries.GetStockByProductId;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product mappings
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category.Name))
            .ForMember(d => d.AvailableStock, opt => opt.MapFrom(s => s.Stock != null ? s.Stock.AvailableQuantity : 0));
        
        CreateMap<Product, ProductDetailDto>()
            .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category.Name))
            .ForMember(d => d.Stock, opt => opt.MapFrom(s => s.Stock));
        
        // Category mappings
        CreateMap<Category, CategoryDto>()
            .ForMember(d => d.ProductCount, opt => opt.MapFrom(s => s.Products.Count));
        
        CreateMap<Category, CategoryDetailDto>()
            .ForMember(d => d.SubCategories, opt => opt.MapFrom(s => s.SubCategories));
        
        // Customer mappings
        CreateMap<Customer, CustomerProfileDto>();
        CreateMap<Address, AddressDto>();
        
        // Cart mappings
        CreateMap<Cart, CartDto>();
        CreateMap<CartItem, CartItemDto>()
            .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product.Name))
            .ForMember(d => d.ProductImageUrl, opt => opt.MapFrom(s => s.Product.ImageUrl));
        
        // Order mappings
        CreateMap<Order, OrderDto>();
        CreateMap<Order, OrderDetailDto>();
        CreateMap<OrderItem, OrderItemDto>();
        
        // Stock mappings
        CreateMap<Stock, StockDto>()
            .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product.Name));
    }
}

