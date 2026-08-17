using FluentValidation;
using Madely.Application.DTOs.Cart;

namespace Madely.Application.Validators.Cart
{
    public class AddToCartDtoValidator
        : AbstractValidator<AddToCartDto>
    {
        public AddToCartDtoValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0)
                .WithMessage("ProductId must be greater than 0.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0.");
        }
    }
}