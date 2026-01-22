using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateToken(Customer customer);
    (bool IsValid, string? UserId, string? Email) ValidateToken(string token);
}

