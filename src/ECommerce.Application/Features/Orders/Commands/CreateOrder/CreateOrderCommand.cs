using MediatR;

namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderCommand : IRequest<CreateOrderResponse>
{
    public Guid CustomerId { get; init; }
    public Guid? ShippingAddressId { get; init; }
    public string? Notes { get; init; }
    
    // Optional: Override shipping address
    public string? ShippingFirstName { get; init; }
    public string? ShippingLastName { get; init; }
    public string? ShippingStreet { get; init; }
    public string? ShippingStreet2 { get; init; }
    public string? ShippingCity { get; init; }
    public string? ShippingState { get; init; }
    public string? ShippingCountry { get; init; }
    public string? ShippingZipCode { get; init; }
    public string? ShippingPhone { get; init; }
}

public class CreateOrderResponse
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}

