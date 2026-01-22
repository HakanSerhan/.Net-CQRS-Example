using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Payments.Queries.GetPaymentStatus;

public class GetPaymentStatusQueryHandler : IRequestHandler<GetPaymentStatusQuery, PaymentStatusDto?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPaymentStatusQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaymentStatusDto?> Handle(GetPaymentStatusQuery request, CancellationToken cancellationToken)
    {
        var payment = await _unitOfWork.Payments.GetByIdAsync(request.PaymentId, cancellationToken);
        
        if (payment == null)
            return null;

        return new PaymentStatusDto
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            Amount = payment.Amount,
            Currency = payment.Currency,
            Method = payment.Method,
            Status = payment.Status,
            TransactionId = payment.TransactionId,
            FailureReason = payment.FailureReason,
            CreatedAt = payment.CreatedAt,
            PaidAt = payment.PaidAt
        };
    }
}

