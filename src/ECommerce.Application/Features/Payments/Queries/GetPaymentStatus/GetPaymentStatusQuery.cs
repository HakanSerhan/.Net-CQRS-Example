using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.Payments.Queries.GetPaymentStatus;

public record GetPaymentStatusQuery(Guid PaymentId) : IRequest<PaymentStatusDto?>;

public class PaymentStatusDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public string? TransactionId { get; set; }
    public string? FailureReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}

