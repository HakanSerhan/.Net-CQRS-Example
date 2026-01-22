using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.Payments.Commands.CreatePayment;

public record CreatePaymentCommand : IRequest<CreatePaymentResponse>
{
    public Guid OrderId { get; init; }
    public PaymentMethod Method { get; init; }
    public string? CardNumber { get; init; }
    public string? CardHolderName { get; init; }
    public string? ExpiryMonth { get; init; }
    public string? ExpiryYear { get; init; }
    public string? CVV { get; init; }
}

public class CreatePaymentResponse
{
    public Guid PaymentId { get; set; }
    public string? TransactionId { get; set; }
    public PaymentStatus Status { get; set; }
    public string? Message { get; set; }
}

