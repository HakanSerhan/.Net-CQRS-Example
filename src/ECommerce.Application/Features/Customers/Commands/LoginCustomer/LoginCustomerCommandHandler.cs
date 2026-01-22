using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Customers.Commands.LoginCustomer;

public class LoginCustomerCommandHandler : IRequestHandler<LoginCustomerCommand, LoginCustomerResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public LoginCustomerCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<LoginCustomerResponse> Handle(LoginCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByEmailAsync(request.Email.ToLower(), cancellationToken);
        
        if (customer == null)
        {
            throw new BadRequestException("Invalid email or password");
        }

        if (!customer.IsActive)
        {
            throw new BadRequestException("Account is deactivated");
        }

        if (!_passwordHasher.VerifyPassword(request.Password, customer.PasswordHash))
        {
            throw new BadRequestException("Invalid email or password");
        }

        // Update last login
        customer.LastLoginAt = DateTime.UtcNow;
        await _unitOfWork.Customers.UpdateAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _jwtService.GenerateToken(customer);

        return new LoginCustomerResponse
        {
            CustomerId = customer.Id,
            Email = customer.Email,
            FullName = customer.FullName,
            Token = token
        };
    }
}

