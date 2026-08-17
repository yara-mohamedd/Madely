using FluentValidation;
using Madely.Application.DTOs.Cart;

namespace Madely.Application.Validators.Cart
{
    public class UpdateCartItemDtoValidator
        : AbstractValidator<UpdateCartItemDto>
    {
        public UpdateCartItemDtoValidator()
        {
            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0.");
        }
    }
}