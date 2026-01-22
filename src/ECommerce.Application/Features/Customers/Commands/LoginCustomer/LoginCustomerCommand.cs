using MediatR;

namespace ECommerce.Application.Features.Customers.Commands.LoginCustomer;

public record LoginCustomerCommand : IRequest<LoginCustomerResponse>
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

public class LoginCustomerResponse
{
    public Guid CustomerId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}

