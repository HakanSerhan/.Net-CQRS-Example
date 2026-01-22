using MediatR;

namespace ECommerce.Application.Features.Customers.Commands.RegisterCustomer;

public record RegisterCustomerCommand : IRequest<RegisterCustomerResponse>
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Phone { get; init; }
}

public class RegisterCustomerResponse
{
    public Guid CustomerId { get; set; }
    public string Token { get; set; } = string.Empty;
}

