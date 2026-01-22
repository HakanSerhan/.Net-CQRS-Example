using FluentValidation;

namespace ECommerce.Application.Features.Payments.Commands.CreatePayment;

public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("Order ID is required");

        RuleFor(x => x.Method)
            .IsInEnum().WithMessage("Invalid payment method");

        When(x => x.Method == Domain.Enums.PaymentMethod.CreditCard || 
                  x.Method == Domain.Enums.PaymentMethod.DebitCard, () =>
        {
            RuleFor(x => x.CardNumber)
                .NotEmpty().WithMessage("Card number is required")
                .CreditCard().WithMessage("Invalid card number");

            RuleFor(x => x.CardHolderName)
                .NotEmpty().WithMessage("Card holder name is required");

            RuleFor(x => x.ExpiryMonth)
                .NotEmpty().WithMessage("Expiry month is required")
                .Matches(@"^(0[1-9]|1[0-2])$").WithMessage("Invalid expiry month");

            RuleFor(x => x.ExpiryYear)
                .NotEmpty().WithMessage("Expiry year is required")
                .Matches(@"^\d{2}$").WithMessage("Invalid expiry year");

            RuleFor(x => x.CVV)
                .NotEmpty().WithMessage("CVV is required")
                .Matches(@"^\d{3,4}$").WithMessage("Invalid CVV");
        });
    }
}

