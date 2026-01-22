using FluentValidation;

namespace ECommerce.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Customer ID is required");

        When(x => !x.ShippingAddressId.HasValue, () =>
        {
            RuleFor(x => x.ShippingFirstName)
                .NotEmpty().WithMessage("Shipping first name is required when no address is selected");
            RuleFor(x => x.ShippingLastName)
                .NotEmpty().WithMessage("Shipping last name is required when no address is selected");
            RuleFor(x => x.ShippingStreet)
                .NotEmpty().WithMessage("Shipping street is required when no address is selected");
            RuleFor(x => x.ShippingCity)
                .NotEmpty().WithMessage("Shipping city is required when no address is selected");
            RuleFor(x => x.ShippingCountry)
                .NotEmpty().WithMessage("Shipping country is required when no address is selected");
            RuleFor(x => x.ShippingZipCode)
                .NotEmpty().WithMessage("Shipping zip code is required when no address is selected");
        });
    }
}

