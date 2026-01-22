using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Payments.Commands.CreatePayment;

public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, CreatePaymentResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreatePaymentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CreatePaymentResponse> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken);
        if (order == null)
        {
            throw new NotFoundException(nameof(Order), request.OrderId);
        }

        if (order.Status != OrderStatus.Pending)
        {
            throw new BadRequestException("Order is not in pending status");
        }

        // Check if payment already exists
        var existingPayment = await _unitOfWork.Payments.GetByOrderIdAsync(request.OrderId, cancellationToken);
        if (existingPayment != null && existingPayment.Status == PaymentStatus.Completed)
        {
            throw new BadRequestException("Payment already completed for this order");
        }

        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = request.OrderId,
            Amount = order.TotalAmount,
            Currency = "TRY",
            Method = request.Method,
            Status = PaymentStatus.Processing,
            CreatedAt = DateTime.UtcNow
        };

        // Simulate payment processing
        // In real scenario, this would call a payment gateway
        var (success, transactionId, message) = await ProcessPaymentAsync(request, order.TotalAmount);

        if (success)
        {
            payment.Status = PaymentStatus.Completed;
            payment.TransactionId = transactionId;
            payment.PaidAt = DateTime.UtcNow;

            // Update order status
            order.Status = OrderStatus.Confirmed;
            order.ConfirmedAt = DateTime.UtcNow;
            await _unitOfWork.Orders.UpdateAsync(order, cancellationToken);
        }
        else
        {
            payment.Status = PaymentStatus.Failed;
            payment.FailureReason = message;
            payment.FailedAt = DateTime.UtcNow;
        }

        await _unitOfWork.Payments.AddAsync(payment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreatePaymentResponse
        {
            PaymentId = payment.Id,
            TransactionId = payment.TransactionId,
            Status = payment.Status,
            Message = success ? "Payment successful" : message
        };
    }

    private Task<(bool Success, string? TransactionId, string? Message)> ProcessPaymentAsync(
        CreatePaymentCommand request, 
        decimal amount)
    {
        // Simulate payment gateway processing
        // In real implementation, this would integrate with Stripe, PayPal, etc.
        
        // For demo purposes, always succeed if card number ends with even digit
        var lastDigit = request.CardNumber?.LastOrDefault() ?? '0';
        var success = int.TryParse(lastDigit.ToString(), out var digit) && digit % 2 == 0;

        if (success)
        {
            var transactionId = $"TXN-{Guid.NewGuid():N}".ToUpper()[..20];
            return Task.FromResult((true, transactionId, (string?)null));
        }

        return Task.FromResult((false, (string?)null, "Payment declined by card issuer"));
    }
}

